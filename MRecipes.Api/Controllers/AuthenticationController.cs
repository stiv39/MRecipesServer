using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MRecipes.Api.Contracts;
using MRecipes.Api.Models;
using MRecipes.Api.Persistence;
using MRecipes.Api.Services;

namespace MRecipes.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly MRecipesDbContext _dbContext;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IPasswordService _passwordService;

    public AuthenticationController(MRecipesDbContext dbContext, IJwtTokenGenerator tokenGenerator, IPasswordService passwordService)
    {
        _dbContext = dbContext;
        _tokenGenerator = tokenGenerator;
        _passwordService = passwordService;
    }

    [HttpPost("/register")]
    public async Task<IActionResult> Register([FromBody] Contracts.RegisterDto request, CancellationToken cancellationToken)
    {
        if (request.BirthDate > DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest("Birth date cannot be in the future");
        }

        var name = request.Name.Trim();
        var email = request.Email.Trim().ToLowerInvariant();

        var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email || u.Name == name, cancellationToken);

        if (existingUser != null)
        {
            return BadRequest();
        }
        var id = Guid.NewGuid();

        var hash = _passwordService.EncryptPassword(request.Password, out string salt);

        var user = new User
        {
            Id = id,
            Email = email,
            Name = name,
            BirthDate = request.BirthDate!.Value,
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = UserRole.User 
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok();
    }

    [HttpPost("/login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken cancellationToken)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email, cancellationToken);

        bool passwordIsValid;
        if (user == null)
        {
            // Hash anyway, so the response time does not reveal that the email is unknown
            _passwordService.EncryptPassword(dto.Password, out _);
            passwordIsValid = false;
        }
        else
        {
            passwordIsValid = _passwordService.VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt);
        }

        // Same response for every reason, so it does not reveal which emails are registered
        if (user == null || !passwordIsValid || user.Role != UserRole.Admin)
        {
            return Unauthorized();
        }

        var token = _tokenGenerator.GenerateToken(user);

        var response = new LoginResponse(user.Role.ToString(), token);

        return Ok(response);
    }
}

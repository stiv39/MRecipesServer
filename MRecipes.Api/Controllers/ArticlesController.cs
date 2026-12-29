using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MRecipes.Api.Contracts;
using MRecipes.Api.Identity;
using MRecipes.Api.Mappers;
using MRecipes.Api.Services;
using System.Security.Claims;
using System.Text.Json;

namespace MRecipes.Api.Controllers;

[ApiController]
[Route("/[controller]")]
public class ArticlesController : ControllerBase
{
    private readonly IArticleService _articleService;
    private readonly IArticleCommentService _articleCommentService;
    private readonly IArticleMapper _articleMapper;

    public ArticlesController(
        IArticleService articleService,
        IArticleCommentService articleCommentService,
        IArticleMapper articleMapper)
    {
        _articleService = articleService;
        _articleCommentService = articleCommentService;
        _articleMapper = articleMapper;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetArticleById(Guid id, CancellationToken cancellationToken)
    {
        var article = await _articleService.GetArticleByIdAsync(id, cancellationToken);

        if (article == null)
        {
            return NotFound();
        }

        var dto = _articleMapper.ToArticleDetailsDto(article);

        return Ok(dto);
    }

    [HttpGet]
    public async Task<IActionResult> GetArticles(string? searchTerm, string? tags, CancellationToken cancellationToken)
    {
        var articles = await _articleService.GetArticlesAsync(searchTerm, tags, cancellationToken);

        return Ok(_articleMapper.ToArticleResponse(articles));
    }

    [Authorize]
    [RequiresClaim(ClaimTypes.Role, "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateArticle([FromForm] IFormFile? image, [FromForm] string dto, CancellationToken cancellationToken)
    {
        var dtoParsed = ParseDto<AddArticleDto>(dto);

        var error = await ValidateArticleAsync(dtoParsed, image, cancellationToken);
        if (error != null)
        {
            return BadRequest(error);
        }

        return Ok(await _articleService.CreateArticleAsync(dtoParsed!, image, cancellationToken));
    }

    [Authorize(Policy = IdentityData.RoleUserPolicyName)]
    [HttpPut]
    public async Task<IActionResult> UpdateArticle([FromForm] IFormFile? image, [FromForm] string dto, CancellationToken cancellationToken)
    {
        var dtoParsed = ParseDto<UpdateArticleDto>(dto);

        var error = await ValidateArticleAsync(dtoParsed, image, cancellationToken);
        if (error != null)
        {
            return BadRequest(error);
        }

        var result = await _articleService.UpdateArticleAsync(dtoParsed!, image, cancellationToken);

        return result ? Ok() : NotFound();
    }

    [Authorize(Policy = IdentityData.RoleUserPolicyName)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteArticle(Guid id, CancellationToken cancellationToken)
    {
        var result = await _articleService.DeleteArticleAsync(id, cancellationToken);

        return result ? NoContent() : NotFound();
    }

    [EnableRateLimiting(RateLimitPolicies.Comments)]
    [HttpPost("comment")]
    public async Task<IActionResult> CreateArticleComment([FromBody] ArticleCommentRequest request, CancellationToken cancellationToken)
    {
        var result = await _articleCommentService.CreateArticleCommentAsync(request, cancellationToken);

        return result ? Ok() : NotFound();
    }

    [Authorize(Policy = IdentityData.RoleUserPolicyName)]
    [HttpDelete("comment/{id}")]
    public async Task<IActionResult> DeleteArticleComment(Guid id, CancellationToken cancellationToken)
    {
        var result = await _articleCommentService.DeleteArticleCommentAsync(id, cancellationToken);

        return result ? NoContent() : NotFound();
    }

    private static T? ParseDto<T>(string dto) where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(dto);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private async Task<string?> ValidateArticleAsync(AddArticleDto? dto, IFormFile? image, CancellationToken cancellationToken)
    {
        if (dto == null)
        {
            return "Invalid recipe data";
        }

        // The lists can be null when the JSON contains an explicit null
        if (string.IsNullOrWhiteSpace(dto.Title) ||
            string.IsNullOrWhiteSpace(dto.Description) ||
            !HasText(dto.Ingredients) ||
            !HasText(dto.Steps) ||
            !HasText(dto.Tags))
        {
            return "Fill all mandatory fields";
        }

        var unknownTags = await _articleService.GetUnknownTagsAsync(dto.Tags, cancellationToken);
        if (unknownTags.Count > 0)
        {
            return $"Unknown tags: {string.Join(", ", unknownTags)}";
        }

        if (image != null && !await ImageValidator.IsImageAsync(image, cancellationToken))
        {
            return "Image must be a JPEG, PNG, GIF or WebP file";
        }

        return null;
    }

    private static bool HasText(List<string>? values)
    {
        return values != null && values.Any(value => !string.IsNullOrWhiteSpace(value));
    }
}

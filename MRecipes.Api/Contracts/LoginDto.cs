using System.ComponentModel.DataAnnotations;

namespace MRecipes.Api.Contracts;

public class LoginDto
{
    [Required, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Password { get; set; } = string.Empty;
}

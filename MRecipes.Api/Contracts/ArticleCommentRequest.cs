using System.ComponentModel.DataAnnotations;

namespace MRecipes.Api.Contracts;

public class ArticleCommentRequest
{
    public Guid ArticleId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;
}

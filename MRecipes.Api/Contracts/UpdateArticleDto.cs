using System.Text.Json.Serialization;

namespace MRecipes.Api.Contracts;

public class UpdateArticleDto : AddArticleDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
}

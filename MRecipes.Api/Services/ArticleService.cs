using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MRecipes.Api.Contracts;
using MRecipes.Api.Models;
using MRecipes.Api.Persistence;

namespace MRecipes.Api.Services;

public interface IArticleService
{
    Task<Article?> GetArticleByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<List<Article>> GetArticlesAsync(string? searchTerm, string? tags, CancellationToken cancellationToken);
    Task<Guid> CreateArticleAsync(AddArticleDto dto, IFormFile? formFile, CancellationToken cancellationToken);
    Task<bool> UpdateArticleAsync(UpdateArticleDto dto, IFormFile? formFile, CancellationToken cancellationToken);
    Task<bool> DeleteArticleAsync(Guid id, CancellationToken cancellationToken);
    Task<List<Tag>> GetArticleTagsAsync(CancellationToken cancellationToken);
    Task<List<string>> GetUnknownTagsAsync(List<string> tags, CancellationToken cancellationToken);
}

public class ArticleService : IArticleService
{
    private readonly MRecipesDbContext _dbContext;

    public ArticleService(MRecipesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Article?> GetArticleByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Articles
            .Include(a => a.Author)
            .Include(a => a.Image)
            .Include(a => a.Tags).ThenInclude(t => t.Tag)
            .Include(a => a.Ingredients)
            .Include(a => a.Steps)
            .Include(a => a.Comments)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<List<Article>> GetArticlesAsync(string? searchTerm, string? tags, CancellationToken cancellationToken)
    {
        var articles = await _dbContext.Articles
          .Include(a => a.Author)
          .Include(a => a.Image)
          .Include(a => a.Tags).ThenInclude(t => t.Tag)
          .OrderByDescending(a => a.DateAdded)
          .ToListAsync(cancellationToken);

        if (searchTerm != null && searchTerm != "")
        {
            articles = articles.Where(article => article.Title.Contains(searchTerm, StringComparison.CurrentCultureIgnoreCase)).ToList();
        }

        if (tags != null && tags.Length != 0)
        {
            var tagsArray = tags.Split(",").ToList();
            articles = articles.Where(article => tagsArray.All(tag => article.Tags.Any(articleTag => articleTag.Tag.Name.ToLower() == tag.Trim().ToLower()))).ToList();
        }

        return articles;
    }

    public async Task<Guid> CreateArticleAsync(AddArticleDto dto, IFormFile? formFile, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();

        var articleToAdd = new Article
        {
            Id = id,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Steps = CreateSteps(dto.Steps, id),
            Ingredients = CreateIngredients(dto.Ingredients, id),
            DateAdded = DateTime.Now,
            AuthorId = Guid.Parse("f0b3d7e5-c3d6-4f91-914d-877c1b63c1f5"),
            Tags = await CreateArticleTagsAsync(dto.Tags, id, cancellationToken)
        };

        if (formFile != null)
        {
            var bytes = await GetBytesAsync(formFile, cancellationToken);

            articleToAdd.Image = new ArticleImage { ArticleId = id, Image = bytes };
        }

        _dbContext.Articles.Add(articleToAdd);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return id;
    }

    public async Task<bool> UpdateArticleAsync(UpdateArticleDto dto, IFormFile? formFile, CancellationToken cancellationToken)
    {
        var articleFromDb = await _dbContext.Articles
            .Include(a => a.Ingredients)
            .Include(a => a.Tags)
            .Include(a => a.Image)
            .Include(a => a.Steps)
            .FirstOrDefaultAsync(a => a.Id == dto.Id, cancellationToken);

        if (articleFromDb == null)
        {
            return false;
        }

        if (formFile != null)
        {
            var bytes = await GetBytesAsync(formFile, cancellationToken);

            articleFromDb.Image = new ArticleImage { ArticleId = articleFromDb.Id, Image = bytes };
        }

        articleFromDb.Title = dto.Title.Trim();
        articleFromDb.Description = dto.Description.Trim();
        articleFromDb.Steps = CreateSteps(dto.Steps, articleFromDb.Id);
        articleFromDb.Ingredients = CreateIngredients(dto.Ingredients, articleFromDb.Id);
        articleFromDb.Tags = await CreateArticleTagsAsync(dto.Tags, articleFromDb.Id, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteArticleAsync(Guid id, CancellationToken cancellationToken)
    {
        var articleToDelete = await _dbContext.Articles
            .Include(a => a.Tags)
            .Include(a => a.Steps)
            .Include(a => a.Ingredients)
            .Include(a => a.Comments)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (articleToDelete == null)
        {
            return false;
        }

        _dbContext.Remove(articleToDelete);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<Tag>> GetArticleTagsAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Tags.ToListAsync(cancellationToken);
    }

    public async Task<List<string>> GetUnknownTagsAsync(List<string> tags, CancellationToken cancellationToken)
    {
        var dbTags = await _dbContext.Tags.ToListAsync(cancellationToken);

        return tags
            .Where(tag => !dbTags.Any(dbTag => IsSameTag(dbTag, tag)))
            .ToList();
    }

    private async Task<List<ArticleTag>> CreateArticleTagsAsync(List<string> tags, Guid articleId, CancellationToken cancellationToken)
    {
        var dbTags = await _dbContext.Tags.ToListAsync(cancellationToken);

        // Look up each name once, so repeated names are stored only once
        return tags
            .Select(tag => dbTags.FirstOrDefault(dbTag => IsSameTag(dbTag, tag)))
            .OfType<Tag>()
            .DistinctBy(tag => tag.Id)
            .Select(tag => new ArticleTag { ArticleId = articleId, TagId = tag.Id })
            .ToList();
    }

    private static bool IsSameTag(Tag tag, string? name)
    {
        return string.Equals(tag.Name, name?.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private static List<Step> CreateSteps(List<string> steps, Guid articleId)
    {
        return steps
            .Where(step => !string.IsNullOrWhiteSpace(step))
            .Select((step, index) => new Step { ArticleId = articleId, Name = step.Trim(), Position = index })
            .ToList();
    }

    private static List<Ingredient> CreateIngredients(List<string> ingredients, Guid articleId)
    {
        return ingredients
            .Where(ingredient => !string.IsNullOrWhiteSpace(ingredient))
            .Select((ingredient, index) => new Ingredient { ArticleId = articleId, Name = ingredient.Trim(), Position = index })
            .ToList();
    }

    private static async Task<byte[]> GetBytesAsync(IFormFile file, CancellationToken cancellationToken)
    {
        byte[] imageBytes;
        using (var memoryStream = new MemoryStream())
        {
            await file.CopyToAsync(memoryStream, cancellationToken);
            imageBytes = memoryStream.ToArray();
        }

        return imageBytes;
    }
}

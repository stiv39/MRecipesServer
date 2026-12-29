using Microsoft.EntityFrameworkCore;
using MRecipes.Api.Contracts;
using MRecipes.Api.Models;
using MRecipes.Api.Persistence;

namespace MRecipes.Api.Services;

public interface IArticleCommentService
{
    Task<bool> CreateArticleCommentAsync(ArticleCommentRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteArticleCommentAsync(Guid id, CancellationToken cancellationToken);
}

public class ArticleCommentService : IArticleCommentService
{
    private readonly MRecipesDbContext _dbContext;

    public ArticleCommentService(MRecipesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> CreateArticleCommentAsync(ArticleCommentRequest request, CancellationToken cancellationToken)
    {
        var articleExists = await _dbContext.Articles.AnyAsync(a => a.Id == request.ArticleId, cancellationToken);

        if (!articleExists)
        {
            return false;
        }

        _dbContext.ArticleComments.Add(new ArticleComment
        {
            ArticleId = request.ArticleId,
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            DateAdded = DateTime.Now
        });
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteArticleCommentAsync(Guid id, CancellationToken cancellationToken)
    {
        var comment = await _dbContext.ArticleComments.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (comment == null)
        {
            return false;
        }

        _dbContext.Remove(comment);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}

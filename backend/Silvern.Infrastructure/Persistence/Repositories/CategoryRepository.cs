using Microsoft.EntityFrameworkCore;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;

namespace Silvern.Infrastructure.Persistence.Repositories;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    public Task<Category?> GetByIdAsync(int userId, int id, CancellationToken cancellationToken = default)
    {
        return context.Categories
            .FirstOrDefaultAsync(category => category.UserId == userId && category.Id == id, cancellationToken);
    }

    public Task<bool> ExistsByNormalizedNameAsync(
        int userId,
        string normalizedName,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return context.Categories
            .AsNoTracking()
            .AnyAsync(
                category => category.UserId == userId
                    && category.NormalizedName == normalizedName
                    && (excludeId == null || category.Id != excludeId),
                cancellationToken);
    }

    public async Task<(IReadOnlyList<Category> Items, int TotalCount)> GetPagedAsync(
        int userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Categories
            .AsNoTracking()
            .Where(category => category.UserId == userId);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(category => category.NormalizedName)
            .ThenBy(category => category.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await context.Categories.AddAsync(category, cancellationToken);
    }

    public void Remove(Category category)
    {
        context.Categories.Remove(category);
    }
}

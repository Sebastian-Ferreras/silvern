using Silvern.Domain.Entities;

namespace Silvern.Application.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(int userId, int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByNormalizedNameAsync(int userId, string normalizedName, int? excludeId = null, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Category> Items, int TotalCount)> GetPagedAsync(int userId, int page, int pageSize, CancellationToken cancellationToken = default);

    Task AddAsync(Category category, CancellationToken cancellationToken = default);

    void Remove(Category category);
}

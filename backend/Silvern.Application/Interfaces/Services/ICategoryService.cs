using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Categories;
using Silvern.Application.DTOs.Response.Categories;

namespace Silvern.Application.Interfaces.Services;

public interface ICategoryService
{
    Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);

    Task<CategoryResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PagedResponse<CategoryResponse>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
}

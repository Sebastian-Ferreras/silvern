using FluentValidation;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Categories;
using Silvern.Application.DTOs.Response.Categories;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Interfaces.Services;
using Silvern.Application.Mappings;
using Silvern.Application.Validators.Extensions;
using Silvern.Domain.Entities;

namespace Silvern.Application.Services;

public class CategoryService(
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IValidator<CreateCategoryRequest> createValidator,
    IValidator<PaginationParams> paginationValidator) : ICategoryService
{
    private const string NameAlreadyExistsMessage = "Ya existe una categoría con ese nombre";
    private const string NotFoundMessage = "La categoría no existe";

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var name = request.Name?.Trim() ?? string.Empty;

        await createValidator.ValidateOrThrowAsync(new CreateCategoryRequest(name), cancellationToken);

        var userId = currentUserService.UserId;
        var normalizedName = Category.NormalizeName(name);

        if (await categoryRepository.ExistsByNormalizedNameAsync(userId, normalizedName, null, cancellationToken))
        {
            throw new ConflictException(NameAlreadyExistsMessage);
        }

        var category = new Category(name, userId);

        await categoryRepository.AddAsync(category, cancellationToken);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConflictException)
        {
            // Dos altas simultaneas con el mismo nombre pasan la consulta previa y la segunda choca con el indice unico
            throw new ConflictException(NameAlreadyExistsMessage);
        }

        return category.ToResponse();
    }

    public async Task<CategoryResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(currentUserService.UserId, id, cancellationToken);

        if (category is null)
        {
            throw new NotFoundException(NotFoundMessage);
        }

        return category.ToResponse();
    }

    public async Task<PagedResponse<CategoryResponse>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        await paginationValidator.ValidateOrThrowAsync(pagination, cancellationToken);

        var (items, totalCount) = await categoryRepository.GetPagedAsync(
            currentUserService.UserId, pagination.Page, pagination.PageSize, cancellationToken);

        return new PagedResponse<CategoryResponse>(
            items.Select(category => category.ToResponse()).ToList(), pagination.Page, pagination.PageSize, totalCount);
    }
}

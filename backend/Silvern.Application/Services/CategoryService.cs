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
    IExpenseRepository expenseRepository,
    IBudgetRepository budgetRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IValidator<CreateCategoryRequest> createValidator,
    IValidator<UpdateCategoryRequest> updateValidator,
    IValidator<PaginationParams> paginationValidator) : ICategoryService
{
    private const string NameAlreadyExistsMessage = "Ya existe una categoría con ese nombre";
    private const string NotFoundMessage = "La categoría no existe";
    private const string HasRelatedRecordsMessage = "La categoría tiene gastos o presupuestos asociados";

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
        await SaveCategoryAsync(cancellationToken);

        return category.ToResponse();
    }

    public async Task<CategoryResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await FindOwnedAsync(currentUserService.UserId, id, cancellationToken);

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

    public async Task<CategoryResponse> UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var name = request.Name?.Trim() ?? string.Empty;

        await updateValidator.ValidateOrThrowAsync(new UpdateCategoryRequest(name), cancellationToken);

        var userId = currentUserService.UserId;
        var category = await FindOwnedAsync(userId, id, cancellationToken);
        var normalizedName = Category.NormalizeName(name);

        // Se excluye la propia categoria para permitir cambiar solo mayusculas o espacios del mismo nombre
        if (await categoryRepository.ExistsByNormalizedNameAsync(userId, normalizedName, category.Id, cancellationToken))
        {
            throw new ConflictException(NameAlreadyExistsMessage);
        }

        category.Rename(name);

        await SaveCategoryAsync(cancellationToken);

        return category.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId;
        var category = await FindOwnedAsync(userId, id, cancellationToken);

        if (await expenseRepository.ExistsByCategoryAsync(userId, category.Id, cancellationToken)
            || await budgetRepository.ExistsByCategoryAsync(userId, category.Id, cancellationToken))
        {
            throw new ConflictException(HasRelatedRecordsMessage);
        }

        categoryRepository.Remove(category);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Category> FindOwnedAsync(int userId, int id, CancellationToken cancellationToken)
    {
        var category = await categoryRepository.GetByIdAsync(userId, id, cancellationToken);

        return category ?? throw new NotFoundException(NotFoundMessage);
    }

    private async Task SaveCategoryAsync(CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConflictException)
        {
            // Dos escrituras simultaneas con el mismo nombre pasan la consulta previa y la segunda choca con el indice unico
            throw new ConflictException(NameAlreadyExistsMessage);
        }
    }
}

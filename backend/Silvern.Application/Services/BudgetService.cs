using FluentValidation;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Budgets;
using Silvern.Application.DTOs.Response.Budgets;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Interfaces.Services;
using Silvern.Application.Mappings;
using Silvern.Application.Validators.Extensions;
using Silvern.Domain.Entities;
using ValidationException = Silvern.Application.Exceptions.ValidationException;

namespace Silvern.Application.Services;

public class BudgetService(
    IBudgetRepository budgetRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IValidator<CreateBudgetRequest> createValidator,
    IValidator<UpdateBudgetRequest> updateValidator,
    IValidator<BudgetFilterRequest> filterValidator) : IBudgetService
{
    private const string NotFoundMessage = "El presupuesto no existe";
    private const string InvalidCategoryMessage = "La categoría no es válida";
    private const string AlreadyExistsMessage = "Ya existe un presupuesto para esa categoría en ese mes";

    public async Task<BudgetResponse> CreateAsync(CreateBudgetRequest request, CancellationToken cancellationToken = default)
    {
        await createValidator.ValidateOrThrowAsync(request, cancellationToken);

        var userId = currentUserService.UserId;
        var category = await FindCategoryAsync(userId, request.CategoryId!.Value, cancellationToken);

        await EnsureCombinationIsFreeAsync(userId, category.Id, request.Year!.Value, request.Month!.Value, null, cancellationToken);

        var budget = new Budget(request.Year.Value, request.Month.Value, request.LimitAmount!.Value, category, userId);

        await budgetRepository.AddAsync(budget, cancellationToken);
        await SaveBudgetAsync(cancellationToken);

        return budget.ToResponse();
    }

    public async Task<BudgetResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var budget = await FindOwnedAsync(currentUserService.UserId, id, cancellationToken);

        return budget.ToResponse();
    }

    public async Task<PagedResponse<BudgetResponse>> GetPagedAsync(BudgetFilterRequest filter, CancellationToken cancellationToken = default)
    {
        await filterValidator.ValidateOrThrowAsync(filter, cancellationToken);

        var (items, totalCount) = await budgetRepository.GetPagedAsync(currentUserService.UserId, filter, cancellationToken);

        return new PagedResponse<BudgetResponse>(
            items.Select(budget => budget.ToResponse()).ToList(), filter.Page, filter.PageSize, totalCount);
    }

    public async Task<BudgetResponse> UpdateAsync(int id, UpdateBudgetRequest request, CancellationToken cancellationToken = default)
    {
        await updateValidator.ValidateOrThrowAsync(request, cancellationToken);

        var userId = currentUserService.UserId;
        var budget = await FindOwnedAsync(userId, id, cancellationToken);
        var category = await FindCategoryAsync(userId, request.CategoryId!.Value, cancellationToken);

        // Se excluye el propio presupuesto para permitir editar el limite sin cambiar categoria ni mes
        await EnsureCombinationIsFreeAsync(userId, category.Id, request.Year!.Value, request.Month!.Value, budget.Id, cancellationToken);

        budget.Update(request.Year.Value, request.Month.Value, request.LimitAmount!.Value, category);

        await SaveBudgetAsync(cancellationToken);

        return budget.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var budget = await FindOwnedAsync(currentUserService.UserId, id, cancellationToken);

        budgetRepository.Remove(budget);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Budget> FindOwnedAsync(int userId, int id, CancellationToken cancellationToken)
    {
        var budget = await budgetRepository.GetByIdAsync(userId, id, cancellationToken);

        return budget ?? throw new NotFoundException(NotFoundMessage);
    }

    private async Task<Category> FindCategoryAsync(int userId, int categoryId, CancellationToken cancellationToken)
    {
        var category = await categoryRepository.GetByIdAsync(userId, categoryId, cancellationToken);

        // Una categoria ajena no debe distinguirse de una inexistente
        if (category is null)
        {
            throw new ValidationException(new Dictionary<string, string[]>
            {
                [nameof(CreateBudgetRequest.CategoryId)] = [InvalidCategoryMessage]
            });
        }

        return category;
    }

    private async Task EnsureCombinationIsFreeAsync(
        int userId, int categoryId, int year, int month, int? excludeId, CancellationToken cancellationToken)
    {
        if (await budgetRepository.ExistsAsync(userId, categoryId, year, month, excludeId, cancellationToken))
        {
            throw new ConflictException(AlreadyExistsMessage);
        }
    }

    private async Task SaveBudgetAsync(CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConflictException)
        {
            // Dos escrituras simultaneas con la misma combinacion pasan la consulta previa y la segunda choca con el indice unico
            throw new ConflictException(AlreadyExistsMessage);
        }
    }
}

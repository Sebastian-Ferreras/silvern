using FluentValidation;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Expenses;
using Silvern.Application.DTOs.Response.Expenses;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Interfaces.Services;
using Silvern.Application.Mappings;
using Silvern.Application.Validators.Extensions;
using Silvern.Domain.Entities;
using ValidationException = Silvern.Application.Exceptions.ValidationException;

namespace Silvern.Application.Services;

public class ExpenseService(
    IExpenseRepository expenseRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IValidator<CreateExpenseRequest> createValidator,
    IValidator<UpdateExpenseRequest> updateValidator,
    IValidator<ExpenseFilterRequest> filterValidator) : IExpenseService
{
    private const string NotFoundMessage = "El gasto no existe";
    private const string InvalidCategoryMessage = "La categoría no es válida";

    public async Task<ExpenseResponse> CreateAsync(CreateExpenseRequest request, CancellationToken cancellationToken = default)
    {
        await createValidator.ValidateOrThrowAsync(request, cancellationToken);

        var userId = currentUserService.UserId;
        var category = await FindCategoryAsync(userId, request.CategoryId!.Value, cancellationToken);

        var expense = new Expense(
            request.Amount!.Value,
            request.Date!.Value,
            request.Description,
            request.PaymentMethod!.Value,
            category,
            userId);

        await expenseRepository.AddAsync(expense, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return expense.ToResponse();
    }

    public async Task<ExpenseResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var expense = await FindOwnedAsync(currentUserService.UserId, id, cancellationToken);

        return expense.ToResponse();
    }

    public async Task<PagedResponse<ExpenseResponse>> GetPagedAsync(ExpenseFilterRequest filter, CancellationToken cancellationToken = default)
    {
        await filterValidator.ValidateOrThrowAsync(filter, cancellationToken);

        var (items, totalCount) = await expenseRepository.GetPagedAsync(currentUserService.UserId, filter, cancellationToken);

        return new PagedResponse<ExpenseResponse>(
            items.Select(expense => expense.ToResponse()).ToList(), filter.Page, filter.PageSize, totalCount);
    }

    public async Task<ExpenseResponse> UpdateAsync(int id, UpdateExpenseRequest request, CancellationToken cancellationToken = default)
    {
        await updateValidator.ValidateOrThrowAsync(request, cancellationToken);

        var userId = currentUserService.UserId;
        var expense = await FindOwnedAsync(userId, id, cancellationToken);
        var category = await FindCategoryAsync(userId, request.CategoryId!.Value, cancellationToken);

        expense.Update(
            request.Amount!.Value,
            request.Date!.Value,
            request.Description,
            request.PaymentMethod!.Value,
            category);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return expense.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var expense = await FindOwnedAsync(currentUserService.UserId, id, cancellationToken);

        expenseRepository.Remove(expense);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Expense> FindOwnedAsync(int userId, int id, CancellationToken cancellationToken)
    {
        var expense = await expenseRepository.GetByIdAsync(userId, id, cancellationToken);

        return expense ?? throw new NotFoundException(NotFoundMessage);
    }

    private async Task<Category> FindCategoryAsync(int userId, int categoryId, CancellationToken cancellationToken)
    {
        var category = await categoryRepository.GetByIdAsync(userId, categoryId, cancellationToken);

        // Una categoria ajena no debe distinguirse de una inexistente
        if (category is null)
        {
            throw new ValidationException(new Dictionary<string, string[]>
            {
                [nameof(CreateExpenseRequest.CategoryId)] = [InvalidCategoryMessage]
            });
        }

        return category;
    }
}

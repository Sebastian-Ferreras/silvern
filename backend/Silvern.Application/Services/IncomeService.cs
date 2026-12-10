using FluentValidation;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Incomes;
using Silvern.Application.DTOs.Response.Incomes;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Interfaces.Services;
using Silvern.Application.Mappings;
using Silvern.Application.Validators.Extensions;
using Silvern.Domain.Entities;

namespace Silvern.Application.Services;

public class IncomeService(
    IIncomeRepository incomeRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IValidator<CreateIncomeRequest> createValidator,
    IValidator<UpdateIncomeRequest> updateValidator,
    IValidator<IncomeFilterRequest> filterValidator) : IIncomeService
{
    private const string NotFoundMessage = "El ingreso no existe";

    public async Task<IncomeResponse> CreateAsync(CreateIncomeRequest request, CancellationToken cancellationToken = default)
    {
        await createValidator.ValidateOrThrowAsync(request, cancellationToken);

        var income = new Income(
            request.Amount!.Value,
            request.Date!.Value,
            request.Source!,
            request.Description,
            currentUserService.UserId);

        await incomeRepository.AddAsync(income, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return income.ToResponse();
    }

    public async Task<IncomeResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var income = await FindOwnedAsync(currentUserService.UserId, id, cancellationToken);

        return income.ToResponse();
    }

    public async Task<PagedResponse<IncomeResponse>> GetPagedAsync(IncomeFilterRequest filter, CancellationToken cancellationToken = default)
    {
        await filterValidator.ValidateOrThrowAsync(filter, cancellationToken);

        var (items, totalCount) = await incomeRepository.GetPagedAsync(currentUserService.UserId, filter, cancellationToken);

        return new PagedResponse<IncomeResponse>(
            items.Select(income => income.ToResponse()).ToList(), filter.Page, filter.PageSize, totalCount);
    }

    public async Task<IncomeResponse> UpdateAsync(int id, UpdateIncomeRequest request, CancellationToken cancellationToken = default)
    {
        await updateValidator.ValidateOrThrowAsync(request, cancellationToken);

        var income = await FindOwnedAsync(currentUserService.UserId, id, cancellationToken);

        income.Update(
            request.Amount!.Value,
            request.Date!.Value,
            request.Source!,
            request.Description);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return income.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var income = await FindOwnedAsync(currentUserService.UserId, id, cancellationToken);

        incomeRepository.Remove(income);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Income> FindOwnedAsync(int userId, int id, CancellationToken cancellationToken)
    {
        var income = await incomeRepository.GetByIdAsync(userId, id, cancellationToken);

        return income ?? throw new NotFoundException(NotFoundMessage);
    }
}

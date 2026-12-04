using Microsoft.EntityFrameworkCore;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Infrastructure.Persistence.Providers;

namespace Silvern.Infrastructure.Persistence;

public class UnitOfWork(AppDbContext context, IUniqueViolationDetector uniqueViolationDetector) : IUnitOfWork
{
    private const string DuplicateRecordMessage = "Ya existe un registro con esos datos";

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (uniqueViolationDetector.IsUniqueViolation(exception))
        {
            // Dos peticiones simultaneas pasan la validacion previa y la segunda choca con el indice unico
            throw new ConflictException(DuplicateRecordMessage);
        }
    }
}

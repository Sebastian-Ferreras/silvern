using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;

namespace Silvern.Infrastructure.Persistence;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private const int SqliteConstraintErrorCode = 19;
    private const int SqliteUniqueExtendedErrorCode = 2067;
    private const string DuplicateRecordMessage = "Ya existe un registro con esos datos";

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            // Dos peticiones simultaneas pasan la validacion previa y la segunda choca con el indice unico
            throw new ConflictException(DuplicateRecordMessage);
        }
    }

    private static bool IsUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqliteException
        {
            SqliteErrorCode: SqliteConstraintErrorCode,
            SqliteExtendedErrorCode: SqliteUniqueExtendedErrorCode
        };
    }
}

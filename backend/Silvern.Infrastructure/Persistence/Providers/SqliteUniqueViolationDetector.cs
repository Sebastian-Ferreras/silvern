using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Silvern.Infrastructure.Persistence.Providers;

public class SqliteUniqueViolationDetector : IUniqueViolationDetector
{
    private const int SqliteConstraintErrorCode = 19;
    private const int SqliteUniqueExtendedErrorCode = 2067;

    public bool IsUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqliteException
        {
            SqliteErrorCode: SqliteConstraintErrorCode,
            SqliteExtendedErrorCode: SqliteUniqueExtendedErrorCode
        };
    }
}

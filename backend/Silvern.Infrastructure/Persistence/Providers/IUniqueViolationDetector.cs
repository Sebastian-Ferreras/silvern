using Microsoft.EntityFrameworkCore;

namespace Silvern.Infrastructure.Persistence.Providers;

public interface IUniqueViolationDetector
{
    bool IsUniqueViolation(DbUpdateException exception);
}

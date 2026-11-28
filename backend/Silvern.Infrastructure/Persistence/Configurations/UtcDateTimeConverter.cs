using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Silvern.Infrastructure.Persistence.Configurations;

// SQLite devuelve los DateTime con Kind sin especificar y se serializan sin Z; se marcan como UTC al leer
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
{
    public static readonly UtcDateTimeConverter Instance = new();
}

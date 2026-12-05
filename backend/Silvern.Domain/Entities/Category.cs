using System.Text.RegularExpressions;
using Silvern.Domain.Common;
using Silvern.Domain.Exceptions;

namespace Silvern.Domain.Entities;

public partial class Category : BaseEntity, IUserOwnedEntity
{
    private const string NameRequiredMessage = "El nombre es obligatorio";

    public string Name { get; private set; } = null!;

    // Clave de unicidad por usuario: portable entre SQLite y PostgreSQL, a diferencia de NOCASE
    public string NormalizedName { get; private set; } = null!;

    public int UserId { get; private set; }

    // EF Core necesita un constructor sin parametros para materializar la entidad
    private Category()
    {
    }

    public Category(string name, int userId)
    {
        UserId = userId;
        SetName(name);
    }

    public void Rename(string name)
    {
        SetName(name);
    }

    public static string NormalizeName(string name)
    {
        return CollapseSpaces(name).ToUpperInvariant();
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException(NameRequiredMessage);
        }

        Name = CollapseSpaces(name);
        NormalizedName = Name.ToUpperInvariant();
    }

    private static string CollapseSpaces(string name)
    {
        return WhitespaceRegex().Replace(name.Trim(), " ");
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();
}

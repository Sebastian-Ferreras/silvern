using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Silvern.Application.Validators.Incomes;
using Silvern.Domain.Entities;

namespace Silvern.Infrastructure.Persistence.Configurations;

public class IncomeConfiguration : IEntityTypeConfiguration<Income>
{
    private const string TableName = "Incomes";

    public void Configure(EntityTypeBuilder<Income> builder)
    {
        builder.ToTable(TableName);

        builder.HasKey(income => income.Id);

        builder.Property(income => income.Amount)
            .HasPrecision(IncomeValidationRules.AmountPrecision, IncomeValidationRules.AmountScale);

        builder.Property(income => income.Source)
            .HasMaxLength(IncomeValidationRules.SourceMaxLength)
            .IsRequired();

        builder.Property(income => income.Description)
            .HasMaxLength(IncomeValidationRules.DescriptionMaxLength);

        builder.Property(income => income.CreatedAt)
            .HasConversion(UtcDateTimeConverter.Instance);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(income => income.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(income => new { income.UserId, income.Date });
    }
}

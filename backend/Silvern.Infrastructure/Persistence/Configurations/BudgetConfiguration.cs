using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Silvern.Application.Validators.Budgets;
using Silvern.Domain.Entities;

namespace Silvern.Infrastructure.Persistence.Configurations;

public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    private const string TableName = "Budgets";

    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable(TableName);

        builder.HasKey(budget => budget.Id);

        builder.Property(budget => budget.LimitAmount)
            .HasPrecision(BudgetValidationRules.LimitPrecision, BudgetValidationRules.LimitScale);

        builder.Property(budget => budget.CreatedAt)
            .HasConversion(UtcDateTimeConverter.Instance);

        builder.HasOne(budget => budget.Category)
            .WithMany()
            .HasForeignKey(budget => budget.CategoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(budget => budget.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        // No incluye UserId porque la categoria ya pertenece a un solo usuario
        builder.HasIndex(budget => new { budget.CategoryId, budget.Year, budget.Month })
            .IsUnique();
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Silvern.Application.Validators.Expenses;
using Silvern.Domain.Entities;

namespace Silvern.Infrastructure.Persistence.Configurations;

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    private const string TableName = "Expenses";

    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable(TableName);

        builder.HasKey(expense => expense.Id);

        builder.Property(expense => expense.Amount)
            .HasPrecision(ExpenseValidationRules.AmountPrecision, ExpenseValidationRules.AmountScale);

        builder.Property(expense => expense.Description)
            .HasMaxLength(ExpenseValidationRules.DescriptionMaxLength);

        builder.Property(expense => expense.PaymentMethod)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(expense => expense.CreatedAt)
            .HasConversion(UtcDateTimeConverter.Instance);

        builder.HasOne(expense => expense.Category)
            .WithMany()
            .HasForeignKey(expense => expense.CategoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(expense => expense.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(expense => new { expense.UserId, expense.Date });
    }
}

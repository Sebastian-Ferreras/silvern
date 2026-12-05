using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Silvern.Application.Validators.Categories;
using Silvern.Domain.Entities;

namespace Silvern.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    private const string TableName = "Categories";

    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable(TableName);

        builder.HasKey(category => category.Id);

        builder.Property(category => category.Name)
            .IsRequired()
            .HasMaxLength(CategoryValidationRules.NameMaxLength);

        builder.Property(category => category.NormalizedName)
            .IsRequired()
            .HasMaxLength(CategoryValidationRules.NameMaxLength);

        builder.Property(category => category.CreatedAt)
            .HasConversion(UtcDateTimeConverter.Instance);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(category => category.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(category => new { category.UserId, category.NormalizedName })
            .IsUnique();
    }
}

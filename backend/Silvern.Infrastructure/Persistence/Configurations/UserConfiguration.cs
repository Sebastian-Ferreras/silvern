using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Silvern.Application.Validators.Auth;
using Silvern.Domain.Entities;

namespace Silvern.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    private const string TableName = "Users";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable(TableName);

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Name)
            .IsRequired()
            .HasMaxLength(AuthValidationRules.NameMaxLength);

        builder.Property(user => user.Email)
            .IsRequired()
            .HasMaxLength(AuthValidationRules.EmailMaxLength);

        builder.Property(user => user.PasswordHash)
            .IsRequired();

        builder.Property(user => user.CreatedAt)
            .HasConversion(UtcDateTimeConverter.Instance);

        builder.HasIndex(user => user.Email)
            .IsUnique();
    }
}

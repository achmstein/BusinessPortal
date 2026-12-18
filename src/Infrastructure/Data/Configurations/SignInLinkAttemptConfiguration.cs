using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusinessPortal.Infrastructure.Data.Configurations;

public class SignInLinkAttemptConfiguration : IEntityTypeConfiguration<SignInLinkAttempt>
{
    public void Configure(EntityTypeBuilder<SignInLinkAttempt> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Jti).HasMaxLength(64);
        builder.Property(a => a.Outcome).HasMaxLength(20);
        builder.HasIndex(a => a.ReportedAt);
    }
}

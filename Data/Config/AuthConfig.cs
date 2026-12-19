using System;
using ExpenseTracker.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Data.Config;

public class AuthConfig: IEntityTypeConfiguration<Auth>
{
    public  void Configure(EntityTypeBuilder<Auth> builder)
    {
        builder.HasKey((a) => a.UserId);
        builder.Property((a) => a.Username).IsRequired().HasMaxLength(120);
        builder.Property((a) => a.Email).IsRequired().HasMaxLength(120);
        builder.Property((a) => a.HashedPassword).IsRequired();
        builder.Property((a) => a.RefreshToken).IsRequired();
        builder.HasMany((a) => a.expenses)
                .WithOne((e) => e.User)
                .HasForeignKey((e) => e.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
    }
}
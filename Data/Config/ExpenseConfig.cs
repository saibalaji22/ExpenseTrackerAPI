using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTracker.Data.Config;

public class ExpenseConfig: IEntityTypeConfiguration<Expense>
{
    public  void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.HasKey((e) => e.ExpenseId);
        builder.Property((e) => e.Title).IsRequired().HasMaxLength(120);
        builder.Property((e) => e.Notes).IsRequired().HasMaxLength(240);
        builder.Property((e) => e.CreatedAt).IsRequired();
        builder.Property((e) => e.Amount).IsRequired();
        builder.Property((e) => e.UserId).IsRequired();
        builder.Property((e) => e.Amount).HasPrecision(18, 2);

    }
}

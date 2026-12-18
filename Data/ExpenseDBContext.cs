using System;
using Data.Config;
using Microsoft.EntityFrameworkCore;
namespace ExpenseTracker.Data;

public class ExpenseDBContext: DbContext
{
    public DbSet<Auth> Users{get; set;}
    public ExpenseDBContext(DbContextOptions<ExpenseDBContext> options): base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration<Auth>(new AuthConfig());
    }
}
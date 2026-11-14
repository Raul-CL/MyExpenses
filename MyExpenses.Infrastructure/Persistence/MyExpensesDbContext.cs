using Microsoft.EntityFrameworkCore;
using MyExpenses.Domain.Entities;

namespace MyExpenses.Infrastructure.Persistence;

public class MyExpensesDbContext(DbContextOptions<MyExpensesDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Movement> Movements => Set<Movement>();
    public DbSet<Budget> Budgets => Set<Budget>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyExpensesDbContext).Assembly);
    }
}

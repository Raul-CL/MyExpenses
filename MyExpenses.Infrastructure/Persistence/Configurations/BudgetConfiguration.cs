using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyExpenses.Domain.Entities;

namespace MyExpenses.Infrastructure.Persistence.Configurations;

public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable("Budgets");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Year);
        builder.Property(b => b.Month);
        builder.Property(b => b.Limit).HasPrecision(18,2);

        builder.HasOne<User>().WithMany()
        .HasForeignKey(m => m.UserId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => new { b.UserId, b.Year, b.Month }).IsUnique();
    }
}

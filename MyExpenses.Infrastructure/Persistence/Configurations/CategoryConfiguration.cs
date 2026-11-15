using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyExpenses.Domain.Entities;

namespace MyExpenses.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).HasMaxLength(50);
        builder.Property(c => c.Description).HasMaxLength(200);

        builder.HasOne<User>().WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(c => new { c.UserId, c.Name }).IsUnique();

        builder.HasData(
            new { Id = 1, Name = "Comida", Description = "Exclusivo de Supermercado", UserId = (int?)null },
            new { Id = 2, Name = "Transporte", Description = "Gasolina, Uber y transporte público", UserId = (int?)null },
            new { Id = 3, Name = "Gimnasio", Description = "Membresía del gimnasio", UserId = (int?)null },
            new { Id = 4, Name = "Restaurantes", Description = "Comida fuera de casa", UserId = (int?)null },
            new { Id = 5, Name = "Suscripciónes", Description = "Pagos plataformas Netflix, Amazon, etc.", UserId = (int?)null },
            new { Id = 6, Name = "Salario", Description = "Ingresos por salario", UserId = (int?)null }
        );
    }    
}

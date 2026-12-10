using Microsoft.EntityFrameworkCore;
using PetShop.Domain.Entities;
namespace PetShop.Infrastructure.Context;

public class PetShopDbContext(DbContextOptions<PetShopDbContext> options) : DbContext(options)
{
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(e =>
        {
            e.ToTable("Categorias");
            e.HasKey(c => c.Id);
            e.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            e.Property(c => c.Descricao).IsRequired().HasMaxLength(250);
            e.Property(c => c.DataCadastro).HasColumnType("date");
        });
        modelBuilder.Entity<Produto>(e =>
        {
            e.ToTable("Produtos", t =>
            {
                t.HasCheckConstraint("CK_Produtos_Preco", "\"Preco\" > 0");
                t.HasCheckConstraint("CK_Produtos_Quantidade", "\"Quantidade\" >= 0");
            });
            e.HasKey(p => p.Id);
            e.Property(p => p.Nome).IsRequired().HasMaxLength(120);
            e.Property(p => p.Preco).HasPrecision(12, 2);
            e.HasOne(p => p.Categoria).WithMany(c => c.Produtos)
                .HasForeignKey(p => p.CategoriaId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        });
    }
}

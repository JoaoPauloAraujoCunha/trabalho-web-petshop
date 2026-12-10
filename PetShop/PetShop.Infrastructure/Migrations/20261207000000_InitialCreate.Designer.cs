using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PetShop.Infrastructure.Context;
namespace PetShop.Infrastructure.Migrations;

[DbContext(typeof(PetShopDbContext))]
[Migration("20261207000000_InitialCreate")]
public partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.4").HasAnnotation("Relational:MaxIdentifierLength", 63);
        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);
        modelBuilder.Entity("PetShop.Domain.Entities.Categoria", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));
            b.Property<DateOnly>("DataCadastro").HasColumnType("date");
            b.Property<string>("Descricao").IsRequired().HasMaxLength(250).HasColumnType("character varying(250)");
            b.Property<string>("Nome").IsRequired().HasMaxLength(100).HasColumnType("character varying(100)");
            b.HasKey("Id");
            b.ToTable("Categorias");
        });
        modelBuilder.Entity("PetShop.Domain.Entities.Produto", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));
            b.Property<int>("CategoriaId").HasColumnType("integer");
            b.Property<string>("Nome").IsRequired().HasMaxLength(120).HasColumnType("character varying(120)");
            b.Property<decimal>("Preco").HasPrecision(12, 2).HasColumnType("numeric(12,2)");
            b.Property<int>("Quantidade").HasColumnType("integer");
            b.HasKey("Id");
            b.HasIndex("CategoriaId");
            b.ToTable("Produtos", t =>
            {
                t.HasCheckConstraint("CK_Produtos_Preco", "\"Preco\" > 0");
                t.HasCheckConstraint("CK_Produtos_Quantidade", "\"Quantidade\" >= 0");
            });
        });
        modelBuilder.Entity("PetShop.Domain.Entities.Produto", b =>
        {
            b.HasOne("PetShop.Domain.Entities.Categoria", "Categoria").WithMany("Produtos")
                .HasForeignKey("CategoriaId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Categoria");
        });
        modelBuilder.Entity("PetShop.Domain.Entities.Categoria", b => b.Navigation("Produtos"));
    }
}

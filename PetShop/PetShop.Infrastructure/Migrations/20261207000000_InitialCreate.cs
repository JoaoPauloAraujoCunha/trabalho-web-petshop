using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
namespace PetShop.Infrastructure.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categorias",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Descricao = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                DataCadastro = table.Column<DateOnly>(type: "date", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Categorias", x => x.Id));
        migrationBuilder.CreateTable(
            name: "Produtos",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Preco = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                Quantidade = table.Column<int>(type: "integer", nullable: false),
                CategoriaId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Produtos", x => x.Id);
                table.CheckConstraint("CK_Produtos_Preco", "\"Preco\" > 0");
                table.CheckConstraint("CK_Produtos_Quantidade", "\"Quantidade\" >= 0");
                table.ForeignKey("FK_Produtos_Categorias_CategoriaId", x => x.CategoriaId,
                    "Categorias", "Id", onDelete: ReferentialAction.Restrict);
            });
        migrationBuilder.CreateIndex(name: "IX_Produtos_CategoriaId", table: "Produtos", column: "CategoriaId");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Produtos");
        migrationBuilder.DropTable("Categorias");
    }
}

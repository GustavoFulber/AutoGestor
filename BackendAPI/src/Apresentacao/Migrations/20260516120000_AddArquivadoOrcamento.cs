using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apresentacao.Migrations
{
    /// <inheritdoc />
    public partial class AddArquivadoOrcamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Arquivado",
                table: "Orcamentos",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Arquivado",
                table: "Orcamentos");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apresentacao.Migrations
{
    /// <inheritdoc />
    public partial class AddManutencaoKmFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "ManutencoesPeriodicas",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "IntervaloKm",
                table: "ManutencoesPeriodicas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KmAvisoAntecipado",
                table: "ManutencoesPeriodicas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoStatus",
                table: "ManutencoesPeriodicas",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItensPecaOrcamento");

            migrationBuilder.DropTable(
                name: "ItensServicoOrcamento");

            migrationBuilder.DropTable(
                name: "PecasBase");

            migrationBuilder.DropTable(
                name: "TiposServico");

            migrationBuilder.DropTable(
                name: "Orcamentos");

            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "ManutencoesPeriodicas");

            migrationBuilder.DropColumn(
                name: "IntervaloKm",
                table: "ManutencoesPeriodicas");

            migrationBuilder.DropColumn(
                name: "KmAvisoAntecipado",
                table: "ManutencoesPeriodicas");

            migrationBuilder.DropColumn(
                name: "MotivoStatus",
                table: "ManutencoesPeriodicas");
        }
    }
}

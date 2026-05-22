using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apresentacao.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes("Admin123@@@"));
            var senhaHash = Convert.ToBase64String(hash);

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Nome", "Email", "SenhaHash", "Perfil", "Ativo", "CreatedAt" },
                values: new object[]
                {
                    "Administrador",
                    "admin@autogestor.local",
                    senhaHash,
                    1,
                    true,
                    new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc)
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Email",
                keyValue: "admin@autogestor.local");
        }
    }
}

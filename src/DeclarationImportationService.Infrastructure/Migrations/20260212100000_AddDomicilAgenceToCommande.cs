using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDomicilAgenceToCommande : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DomicilAgence",
                table: "Commande",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DomicilAgence",
                table: "Commande");
        }
    }
}

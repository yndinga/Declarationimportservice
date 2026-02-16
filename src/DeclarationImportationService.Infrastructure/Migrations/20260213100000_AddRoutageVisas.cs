using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRoutageVisas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RoutageVisas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    CodeEtat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Partenaire = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PositionTarifaire = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ValeurMin = table.Column<int>(type: "int", nullable: true),
                    ValeurMax = table.Column<int>(type: "int", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoutageVisas", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoutageVisas");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixTarifaireTableNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            RenameTableIfExists(migrationBuilder, "SectionTariffaires", "SectionTarifaires");
            RenameTableIfExists(migrationBuilder, "ChapitreTariffaires", "ChapitreTarifaires");
            RenameTableIfExists(migrationBuilder, "DivisionTariffaires", "DivisionTarifaires");
            RenameTableIfExists(migrationBuilder, "PositionTariffaires", "PositionTarifaires");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            RenameTableIfExists(migrationBuilder, "PositionTarifaires", "PositionTariffaires");
            RenameTableIfExists(migrationBuilder, "DivisionTarifaires", "DivisionTariffaires");
            RenameTableIfExists(migrationBuilder, "ChapitreTarifaires", "ChapitreTariffaires");
            RenameTableIfExists(migrationBuilder, "SectionTarifaires", "SectionTariffaires");
        }

        private static void RenameTableIfExists(MigrationBuilder migrationBuilder, string oldName, string newName)
        {
            migrationBuilder.Sql($"""
                IF OBJECT_ID(N'dbo.{oldName}', N'U') IS NOT NULL
                   AND OBJECT_ID(N'dbo.{newName}', N'U') IS NULL
                BEGIN
                    EXEC sp_rename N'dbo.{oldName}', N'{newName}';
                END
                """);
        }
    }
}

using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(DossierDbContext))]
    [Migration("20260714120000_AddRegimeToPositionTarifaire")]
    public partial class AddRegimeToPositionTarifaire : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH(N'dbo.PositionTarifaires', N'Regime') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[PositionTarifaires]
                        ADD [Regime] nvarchar(10) NOT NULL
                            CONSTRAINT [DF_PositionTarifaires_Regime] DEFAULT N'DI';
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH(N'dbo.PositionTarifaires', N'Regime') IS NOT NULL
                BEGIN
                    IF OBJECT_ID(N'dbo.DF_PositionTarifaires_Regime', N'D') IS NOT NULL
                    BEGIN
                        ALTER TABLE [dbo].[PositionTarifaires]
                            DROP CONSTRAINT [DF_PositionTarifaires_Regime];
                    END;

                    ALTER TABLE [dbo].[PositionTarifaires]
                        DROP COLUMN [Regime];
                END;
                """);
        }
    }
}

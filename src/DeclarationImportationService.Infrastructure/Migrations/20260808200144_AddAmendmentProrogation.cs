using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAmendmentProrogation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID('dbo.Amendements', 'U') IS NOT NULL
                   AND COL_LENGTH('dbo.Amendements', 'Prorogation') IS NULL
                   AND COL_LENGTH('dbo.Amendements', 'ProrogationMois') IS NOT NULL
                BEGIN
                    EXEC sp_rename 'dbo.Amendements.ProrogationMois', 'Prorogation', 'COLUMN';
                END;

                IF OBJECT_ID('dbo.Amendements', 'U') IS NOT NULL
                   AND COL_LENGTH('dbo.Amendements', 'Prorogation') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[Amendements]
                    ADD [Prorogation] int NULL;
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID('dbo.Amendements', 'U') IS NOT NULL
                   AND COL_LENGTH('dbo.Amendements', 'Prorogation') IS NOT NULL
                BEGIN
                    ALTER TABLE [dbo].[Amendements]
                    DROP COLUMN [Prorogation];
                END;
                """);
        }
    }
}

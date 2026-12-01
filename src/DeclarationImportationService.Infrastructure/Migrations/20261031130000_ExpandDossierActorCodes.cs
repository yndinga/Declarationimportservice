using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DeclarationImportationService.Infrastructure.Migrations;

[DbContext(typeof(DossierDbContext))]
[Migration("20261031130000_ExpandDossierActorCodes")]
public class ExpandDossierActorCodes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(name: "OCRE", table: "Dossiers",
            type: "nvarchar(50)", nullable: false, defaultValue: "",
            oldClrType: typeof(string), oldType: "nvarchar(10)", oldDefaultValue: "");
        migrationBuilder.AlterColumn<string>(name: "Transitaire", table: "Dossiers",
            type: "nvarchar(50)", nullable: true,
            oldClrType: typeof(string), oldType: "nvarchar(20)", oldNullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // A rollback must not truncate actor codes already stored by this version.
        migrationBuilder.Sql("""
            IF EXISTS (SELECT 1 FROM [dbo].[Dossiers]
                       WHERE DATALENGTH([OCRE]) > 20 OR DATALENGTH([Transitaire]) > 40)
                THROW 51000, 'Cannot shrink actor code columns: full actor codes are in use.', 1;
            ALTER TABLE [dbo].[Dossiers] ALTER COLUMN [OCRE] nvarchar(10) NOT NULL;
            ALTER TABLE [dbo].[Dossiers] ALTER COLUMN [Transitaire] nvarchar(20) NULL;
            """);
    }
}

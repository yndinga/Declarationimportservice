using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DeclarationImportationService.Infrastructure.Migrations;

[DbContext(typeof(DossierDbContext))]
[Migration("20261031150000_SetOcreLength16")]
public class SetOcreLength16 : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF EXISTS (SELECT 1 FROM [dbo].[Dossiers] WHERE DATALENGTH([OCRE]) > 32)
                THROW 51001, 'OCRE exceeds 16 characters: reconcile existing organisation codes before migration.', 1;
            """);
        migrationBuilder.AlterColumn<string>(name: "OCRE", table: "Dossiers",
            type: "nvarchar(16)", maxLength: 16, nullable: false, defaultValue: "",
            oldClrType: typeof(string), oldType: "nvarchar(50)", oldDefaultValue: "");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(name: "OCRE", table: "Dossiers",
            type: "nvarchar(50)", nullable: false, defaultValue: "",
            oldClrType: typeof(string), oldType: "nvarchar(16)", oldMaxLength: 16, oldDefaultValue: "");
    }
}

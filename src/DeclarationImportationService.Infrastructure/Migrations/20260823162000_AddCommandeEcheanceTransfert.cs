using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations;

[DbContext(typeof(DossierDbContext))]
[Migration("20260823162000_AddCommandeEcheanceTransfert")]
public partial class AddCommandeEcheanceTransfert : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH(N'dbo.Commandes', N'EcheanceTransfert') IS NULL
            BEGIN
                ALTER TABLE [dbo].[Commandes]
                    ADD [EcheanceTransfert] nvarchar(250) NOT NULL
                        CONSTRAINT [DF_Commandes_EcheanceTransfert] DEFAULT N'';
            END;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH(N'dbo.Commandes', N'EcheanceTransfert') IS NOT NULL
            BEGIN
                IF OBJECT_ID(N'dbo.DF_Commandes_EcheanceTransfert', N'D') IS NOT NULL
                BEGIN
                    ALTER TABLE [dbo].[Commandes]
                        DROP CONSTRAINT [DF_Commandes_EcheanceTransfert];
                END;

                ALTER TABLE [dbo].[Commandes]
                    DROP COLUMN [EcheanceTransfert];
            END;
            """);
    }
}

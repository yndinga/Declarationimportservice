using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using DeclarationImportationService.Infrastructure.Data;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations;

[DbContext(typeof(DossierDbContext))]
[Migration("20260821120000_RemoveEtatUsageUI")]
public partial class RemoveEtatUsageUI : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH(N'dbo.Etats', N'UsageUI') IS NOT NULL
            BEGIN
                DECLARE @constraintName sysname;
                SELECT @constraintName = dc.[name]
                FROM sys.default_constraints AS dc
                INNER JOIN sys.columns AS c
                    ON c.[default_object_id] = dc.[object_id]
                WHERE c.[object_id] = OBJECT_ID(N'dbo.Etats')
                  AND c.[name] = N'UsageUI';

                IF @constraintName IS NOT NULL
                    EXEC(N'ALTER TABLE [dbo].[Etats] DROP CONSTRAINT ' + QUOTENAME(@constraintName));

                EXEC(N'ALTER TABLE [dbo].[Etats] DROP COLUMN [UsageUI]');
            END
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH(N'dbo.Etats', N'UsageUI') IS NULL
                ALTER TABLE [dbo].[Etats] ADD [UsageUI] nvarchar(250) NOT NULL CONSTRAINT [DF_Etats_UsageUI] DEFAULT (N'');
            """);
    }
}

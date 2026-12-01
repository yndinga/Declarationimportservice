using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations;

[DbContext(typeof(Data.DossierDbContext))]
[Migration("20260814120000_AddDocumentMetadata")]
public partial class AddDocumentMetadata : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH(N'dbo.Documents', N'Date') IS NULL
                ALTER TABLE [dbo].[Documents] ADD [Date] datetime2(0) NULL;
            IF COL_LENGTH(N'dbo.Documents', N'Reference') IS NULL
                ALTER TABLE [dbo].[Documents] ADD [Reference] nvarchar(100) NULL;
            IF COL_LENGTH(N'dbo.Documents', N'TypeDocument') IS NULL
                ALTER TABLE [dbo].[Documents] ADD [TypeDocument] nvarchar(50) NULL;
            """);

        migrationBuilder.Sql("""
            UPDATE [dbo].[Documents]
            SET [Date] = COALESCE([Date], [CreerLe], SYSUTCDATETIME()),
                [Reference] = COALESCE(NULLIF(LTRIM(RTRIM([Reference])), N''), CONCAT(N'DOC-', REPLACE(CONVERT(nvarchar(36), [Id]), N'-', N''))),
                [TypeDocument] = COALESCE(NULLIF(LTRIM(RTRIM([TypeDocument])), N''), N'PIECE_DECLARATION');
            """);

        migrationBuilder.Sql("""
            ALTER TABLE [dbo].[Documents] ALTER COLUMN [Date] datetime2(0) NOT NULL;
            ALTER TABLE [dbo].[Documents] ALTER COLUMN [Reference] nvarchar(100) NOT NULL;
            ALTER TABLE [dbo].[Documents] ALTER COLUMN [TypeDocument] nvarchar(50) NOT NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Date", table: "Documents");
        migrationBuilder.DropColumn(name: "Reference", table: "Documents");
        migrationBuilder.DropColumn(name: "TypeDocument", table: "Documents");
    }
}

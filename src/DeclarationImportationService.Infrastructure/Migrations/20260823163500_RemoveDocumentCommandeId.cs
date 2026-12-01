using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations;

[DbContext(typeof(DossierDbContext))]
[Migration("20260823163500_RemoveDocumentCommandeId")]
public partial class RemoveDocumentCommandeId : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH(N'dbo.Documents', N'CommandeId') IS NOT NULL
            BEGIN
                IF OBJECT_ID(N'dbo.FK_Documents_Commandes_CommandeId', N'F') IS NOT NULL
                    ALTER TABLE [dbo].[Documents] DROP CONSTRAINT [FK_Documents_Commandes_CommandeId];

                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE [name] = N'IX_Documents_CommandeId'
                      AND [object_id] = OBJECT_ID(N'dbo.Documents'))
                    DROP INDEX [IX_Documents_CommandeId] ON [dbo].[Documents];

                ALTER TABLE [dbo].[Documents] DROP COLUMN [CommandeId];
            END;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "CommandeId",
            table: "Documents",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Documents_CommandeId",
            table: "Documents",
            column: "CommandeId");

        migrationBuilder.AddForeignKey(
            name: "FK_Documents_Commandes_CommandeId",
            table: "Documents",
            column: "CommandeId",
            principalTable: "Commandes",
            principalColumn: "ID",
            onDelete: ReferentialAction.Restrict);
    }
}

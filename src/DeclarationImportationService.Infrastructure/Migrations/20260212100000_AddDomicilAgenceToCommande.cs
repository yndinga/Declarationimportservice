using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDomicilAgenceToCommande : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Table Commandes : ajout DomicilAgence après DomicilBanque (pour la lecture)
            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT 1 FROM sys.columns 
                    WHERE object_id = OBJECT_ID(N'dbo.Commandes') AND name = 'DomicilAgence'
                )
                BEGIN
                    ALTER TABLE [dbo].[Commandes] ADD [DomicilAgence] nvarchar(250) NULL;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1 FROM sys.columns 
                    WHERE object_id = OBJECT_ID(N'dbo.Commandes') AND name = 'DomicilAgence'
                )
                BEGIN
                    ALTER TABLE [dbo].[Commandes] DROP COLUMN [DomicilAgence];
                END
            ");
        }
    }
}

using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(DossierDbContext))]
    [Migration("20260628160000_AddCommandeMotifTransactionModalitesPaiement")]
    public partial class AddCommandeMotifTransactionModalitesPaiement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH(N'dbo.Commandes', N'MotifTransaction') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[Commandes]
                        ADD [MotifTransaction] nvarchar(250) NOT NULL
                            CONSTRAINT [DF_Commandes_MotifTransaction] DEFAULT N'';
                END;

                IF COL_LENGTH(N'dbo.Commandes', N'ModalitesPaiement') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[Commandes]
                        ADD [ModalitesPaiement] nvarchar(250) NULL;
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH(N'dbo.Commandes', N'ModalitesPaiement') IS NOT NULL
                BEGIN
                    ALTER TABLE [dbo].[Commandes]
                        DROP COLUMN [ModalitesPaiement];
                END;

                IF COL_LENGTH(N'dbo.Commandes', N'MotifTransaction') IS NOT NULL
                BEGIN
                    IF OBJECT_ID(N'dbo.DF_Commandes_MotifTransaction', N'D') IS NOT NULL
                    BEGIN
                        ALTER TABLE [dbo].[Commandes]
                            DROP CONSTRAINT [DF_Commandes_MotifTransaction];
                    END;

                    ALTER TABLE [dbo].[Commandes]
                        DROP COLUMN [MotifTransaction];
                END;
                """);
        }
    }
}

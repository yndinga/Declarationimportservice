using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(DossierDbContext))]
    [Migration("20260630203000_AddModalitesPaiementsReferentiel")]
    public partial class AddModalitesPaiementsReferentiel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.ModalitesPaiements', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.ModalitesPaiements
                    (
                        Id uniqueidentifier NOT NULL CONSTRAINT PK_ModalitesPaiements PRIMARY KEY,
                        LegacyId int NULL,
                        Code nvarchar(10) NOT NULL,
                        Description nvarchar(255) NOT NULL,
                        ValideDe datetime2 NULL,
                        Actif bit NOT NULL,
                        CreerLe datetime2(0) NOT NULL,
                        CreerPar nvarchar(max) NULL,
                        ModifierLe datetime2(0) NULL,
                        ModifierPar nvarchar(max) NULL
                    );
                END

                IF NOT EXISTS (
                    SELECT 1 FROM sys.indexes
                    WHERE name = N'IX_ModalitesPaiements_Code'
                      AND object_id = OBJECT_ID(N'dbo.ModalitesPaiements')
                )
                BEGIN
                    CREATE UNIQUE INDEX IX_ModalitesPaiements_Code ON dbo.ModalitesPaiements(Code);
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}

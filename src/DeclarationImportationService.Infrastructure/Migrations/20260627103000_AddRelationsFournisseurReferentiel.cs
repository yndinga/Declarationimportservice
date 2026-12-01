using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(DossierDbContext))]
    [Migration("20260627103000_AddRelationsFournisseurReferentiel")]
    public partial class AddRelationsFournisseurReferentiel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.RelationsFournisseur', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[RelationsFournisseur] (
                        [Id] uniqueidentifier NOT NULL,
                        [Code] nvarchar(50) NOT NULL,
                        [Description] nvarchar(255) NOT NULL,
                        [Actif] bit NOT NULL,
                        [CreerLe] datetime2(0) NOT NULL,
                        [ModifierLe] datetime2(0) NULL,
                        [CreerPar] nvarchar(max) NULL,
                        [ModifierPar] nvarchar(max) NULL,
                        CONSTRAINT [PK_RelationsFournisseur] PRIMARY KEY ([Id])
                    );

                    CREATE UNIQUE INDEX [IX_RelationsFournisseur_Code]
                        ON [dbo].[RelationsFournisseur] ([Code]);
                END;

                MERGE [dbo].[RelationsFournisseur] AS target
                USING (VALUES
                    ('C22C79C9-D0D8-4B73-9517-4C4F02FEC002', N'FILIALE', N'Filiale'),
                    ('41B99521-F0D1-4B84-9959-B32522A7B003', N'SUCCURSALE', N'Succursale'),
                    ('2AF9C439-C1A7-49E4-9062-4F7A2A2A4004', N'REPRESANTANT', N'Représentant'),
                    ('DC914214-1C35-4589-914B-A8E7C65F0005', N'CLIENT ORDINAIRE', N'Client Ordinaire')
                ) AS source ([Id], [Code], [Description])
                ON target.[Code] = source.[Code]
                WHEN MATCHED THEN
                    UPDATE SET
                        [Description] = source.[Description],
                        [Actif] = 1,
                        [ModifierLe] = '2022-08-08T19:55:28',
                        [ModifierPar] = N'System'
                WHEN NOT MATCHED THEN
                    INSERT ([Id], [Code], [Description], [Actif], [CreerLe], [ModifierLe], [CreerPar], [ModifierPar])
                    VALUES (CONVERT(uniqueidentifier, source.[Id]), source.[Code], source.[Description], 1, '2009-04-02T14:20:19', '2022-08-08T19:55:28', N'System', N'System');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.RelationsFournisseur', N'U') IS NOT NULL
                    DROP TABLE [dbo].[RelationsFournisseur];
                """);
        }
    }
}

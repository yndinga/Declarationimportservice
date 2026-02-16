using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRoutageVisas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Création conditionnelle : la table peut déjà exister (script CreateRoutageVisas.sql)
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RoutageVisas')
                BEGIN
                    CREATE TABLE [RoutageVisas] (
                        [Id] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
                        [CodeEtat] nvarchar(50) NULL,
                        [Partenaire] nvarchar(50) NULL,
                        [PositionTarifaire] nvarchar(50) NULL,
                        [ValeurMin] int NULL,
                        [ValeurMax] int NULL,
                        [Actif] bit NOT NULL,
                        CONSTRAINT [PK_RoutageVisas] PRIMARY KEY ([Id])
                    );
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF OBJECT_ID('RoutageVisas', 'U') IS NOT NULL DROP TABLE [RoutageVisas];");
        }
    }
}

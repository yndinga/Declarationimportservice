using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(DossierDbContext))]
    [Migration("20260626123000_DropBureauDouanesModeDeTransport")]
    public partial class DropBureauDouanesModeDeTransport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.BureauxDouanes', N'U') IS NOT NULL
                BEGIN
                    DECLARE @dropFkSql nvarchar(max) = N'';
                    SELECT @dropFkSql += N'ALTER TABLE [dbo].[BureauxDouanes] DROP CONSTRAINT [' + fk.name + N'];'
                    FROM sys.foreign_keys fk
                    INNER JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
                    INNER JOIN sys.columns c ON c.object_id = fkc.parent_object_id AND c.column_id = fkc.parent_column_id
                    WHERE fk.parent_object_id = OBJECT_ID(N'dbo.BureauxDouanes')
                      AND c.name IN (N'ModeDeTransportId', N'ModuleId');
                    IF LEN(@dropFkSql) > 0 EXEC sp_executesql @dropFkSql;

                    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'IX_BureauxDouanes_ModeDeTransportId')
                        DROP INDEX [IX_BureauxDouanes_ModeDeTransportId] ON [dbo].[BureauxDouanes];

                    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'IX_BureauxDouanes_ModuleId')
                        DROP INDEX [IX_BureauxDouanes_ModuleId] ON [dbo].[BureauxDouanes];

                    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'ModeDeTransportId')
                        ALTER TABLE [dbo].[BureauxDouanes] DROP COLUMN [ModeDeTransportId];

                    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'ModuleId')
                        ALTER TABLE [dbo].[BureauxDouanes] DROP COLUMN [ModuleId];
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.BureauxDouanes', N'U') IS NOT NULL
                   AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'ModeDeTransportId')
                    ALTER TABLE [dbo].[BureauxDouanes] ADD [ModeDeTransportId] uniqueidentifier NULL;
                """);
        }
    }
}

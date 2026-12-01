using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(DossierDbContext))]
    [Migration("20260626120000_RenameBureauDouanesModuleIdToModeDeTransportId")]
    public partial class RenameBureauDouanesModuleIdToModeDeTransportId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(BureauDouanesMigrationSql.Up);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(BureauDouanesMigrationSql.Down);
        }
    }

    internal static class BureauDouanesMigrationSql
    {
        public const string Up = """
            IF OBJECT_ID(N'dbo.BureauxDouanes', N'U') IS NOT NULL
            BEGIN
                DECLARE @dropFkSql nvarchar(max) = N'';
                SELECT @dropFkSql += N'ALTER TABLE [dbo].[BureauxDouanes] DROP CONSTRAINT [' + fk.name + N'];'
                FROM sys.foreign_keys fk
                INNER JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
                INNER JOIN sys.columns c ON c.object_id = fkc.parent_object_id AND c.column_id = fkc.parent_column_id
                WHERE fk.parent_object_id = OBJECT_ID(N'dbo.BureauxDouanes')
                  AND c.name IN (N'ModuleId', N'ModeDeTransportId');
                IF LEN(@dropFkSql) > 0 EXEC sp_executesql @dropFkSql;

                IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'IX_BureauxDouanes_ModuleId')
                    DROP INDEX [IX_BureauxDouanes_ModuleId] ON [dbo].[BureauxDouanes];

                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'ModuleId')
                   AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'ModeDeTransportId')
                    EXEC sp_rename N'dbo.BureauxDouanes.ModuleId', N'ModeDeTransportId', N'COLUMN';

                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'ModuleId')
                   AND EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'ModeDeTransportId')
                BEGIN
                    EXEC sp_executesql N'UPDATE [dbo].[BureauxDouanes]
                        SET [ModeDeTransportId] = COALESCE([ModeDeTransportId], [ModuleId]);
                        ALTER TABLE [dbo].[BureauxDouanes] DROP COLUMN [ModuleId];';
                END

                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'ModeDeTransportId')
                    EXEC sp_executesql N'ALTER TABLE [dbo].[BureauxDouanes] ADD [ModeDeTransportId] uniqueidentifier NULL;';

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'IX_BureauxDouanes_ModeDeTransportId')
                    EXEC sp_executesql N'CREATE INDEX [IX_BureauxDouanes_ModeDeTransportId] ON [dbo].[BureauxDouanes] ([ModeDeTransportId]);';

                IF OBJECT_ID(N'dbo.ModeDeTransports', N'U') IS NOT NULL
                   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_BureauxDouanes_ModeDeTransports_ModeDeTransportId')
                    EXEC sp_executesql N'ALTER TABLE [dbo].[BureauxDouanes]
                        ADD CONSTRAINT [FK_BureauxDouanes_ModeDeTransports_ModeDeTransportId]
                        FOREIGN KEY ([ModeDeTransportId]) REFERENCES [dbo].[ModeDeTransports] ([Id]) ON DELETE SET NULL;';
            END
            """;

        public const string Down = """
            IF OBJECT_ID(N'dbo.BureauxDouanes', N'U') IS NOT NULL
            BEGIN
                IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_BureauxDouanes_ModeDeTransports_ModeDeTransportId')
                    ALTER TABLE [dbo].[BureauxDouanes] DROP CONSTRAINT [FK_BureauxDouanes_ModeDeTransports_ModeDeTransportId];

                IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'IX_BureauxDouanes_ModeDeTransportId')
                    DROP INDEX [IX_BureauxDouanes_ModeDeTransportId] ON [dbo].[BureauxDouanes];

                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'ModeDeTransportId')
                   AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'ModuleId')
                    EXEC sp_rename N'dbo.BureauxDouanes.ModeDeTransportId', N'ModuleId', N'COLUMN';

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'IX_BureauxDouanes_ModuleId')
                    EXEC sp_executesql N'CREATE INDEX [IX_BureauxDouanes_ModuleId] ON [dbo].[BureauxDouanes] ([ModuleId]);';

                IF OBJECT_ID(N'dbo.ModeDeTransports', N'U') IS NOT NULL
                   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_BureauxDouanes_ModeDeTransports_ModuleId')
                    EXEC sp_executesql N'ALTER TABLE [dbo].[BureauxDouanes]
                        ADD CONSTRAINT [FK_BureauxDouanes_ModeDeTransports_ModuleId]
                        FOREIGN KEY ([ModuleId]) REFERENCES [dbo].[ModeDeTransports] ([Id]) ON DELETE SET NULL;';
            END
            """;
    }
}

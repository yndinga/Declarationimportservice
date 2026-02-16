-- =====================================================
-- Synchroniser __EFMigrationsHistory
-- À exécuter UNIQUEMENT si la base a déjà les tables
-- (Dossiers, Commandes, LignesCommandes, Routiers, etc.)
-- mais que la table __EFMigrationsHistory est vide ou incomplète.
-- Après exécution, faire : dotnet ef database update
-- =====================================================

-- Vérifier que la table existe
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = '__EFMigrationsHistory')
BEGIN
    CREATE TABLE [dbo].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END
GO

-- Marquer les migrations déjà appliquées (ne pas dupliquer si déjà présentes)
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20250125000000_AddTriggersForCommandeTotals')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20250125000000_AddTriggersForCommandeTotals', N'8.0.10');

IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20250723125159_FullSchemaUpdate')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20250723125159_FullSchemaUpdate', N'8.0.10');

IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20250723195008_UpdateLigneCommandeFields')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20250723195008_UpdateLigneCommandeFields', N'8.0.10');

IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20250723200000_AddTriggersForCommandeTotalsAfterSchema')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20250723200000_AddTriggersForCommandeTotalsAfterSchema', N'8.0.10');

GO
-- Ensuite : dotnet ef database update
-- Sera appliquée uniquement la migration AddReferentielTablesAndFk (tables référentiel + FKs sur Dossier/Commande/LignesCommande).
-- Les tables Dossier, Commande, LignesCommande, Routiers, etc. ne sont pas recréées.

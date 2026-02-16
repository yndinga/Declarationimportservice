-- =============================================================================
-- Fixe UNIQUEMENT la table UniteStatistiques : Id en première colonne, PK sur Id,
-- Code en unique, DEFAULT NEWID() sur Id.
-- À exécuter dans SSMS sur la base MS_DECLARATION si le script complet échoue
-- ou si seule cette table doit être corrigée.
-- =============================================================================
SET NOCOUNT ON;
USE [MS_DECLARATION];
GO

BEGIN TRANSACTION;
BEGIN TRY
    IF OBJECT_ID('UniteStatistiques', 'U') IS NULL
    BEGIN
        RAISERROR('La table UniteStatistiques n''existe pas.', 16, 1);
        RETURN;
    END

    -- 1) Supprimer la FK depuis LignesCommandes
    IF OBJECT_ID('FK_LignesCommandes_UniteStatistiques_UniteStatistique', 'F') IS NOT NULL
        ALTER TABLE [LignesCommandes] DROP CONSTRAINT [FK_LignesCommandes_UniteStatistiques_UniteStatistique];

    -- 2) Remplir Id et le rendre NOT NULL
    UPDATE [UniteStatistiques] SET Id = NEWID() WHERE Id IS NULL;
    IF COL_LENGTH('UniteStatistiques','Id') IS NOT NULL
        ALTER TABLE [UniteStatistiques] ALTER COLUMN [Id] uniqueidentifier NOT NULL;

    -- 3) Supprimer l'ancienne PK (sur Code)
    IF OBJECT_ID('PK_UniteStatistiques', 'PK') IS NOT NULL
        ALTER TABLE [UniteStatistiques] DROP CONSTRAINT [PK_UniteStatistiques];

    -- 4) Créer la nouvelle table avec Id EN PREMIÈRE colonne
    CREATE TABLE [dbo].[UniteStatistiques_new] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NOT NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_UniteStatistiques_new] PRIMARY KEY ([Id])
    );

    -- 5) Copier les données
    INSERT INTO [UniteStatistiques_new] (Id, Code, Nom, Actif, CreerLe, ModifierLe, CreerPar, ModifierPar)
    SELECT Id, Code, Nom, ISNULL(Actif, 1), ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar
    FROM [UniteStatistiques];

    -- 6) Remplacer l'ancienne table par la nouvelle
    DROP TABLE [UniteStatistiques];
    EXEC sp_rename 'UniteStatistiques_new', 'UniteStatistiques';
    EXEC sp_rename 'PK_UniteStatistiques_new', 'PK_UniteStatistiques', 'OBJECT';

    -- 7) Index unique sur Code
    CREATE UNIQUE INDEX [IX_UniteStatistiques_Code] ON [UniteStatistiques] ([Code]);

    -- 8) Id auto-généré à l'insertion
    IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc
                   INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
                   WHERE dc.parent_object_id = OBJECT_ID('UniteStatistiques') AND c.name = 'Id')
        ALTER TABLE [UniteStatistiques] ADD CONSTRAINT [DF_UniteStatistiques_Id] DEFAULT NEWID() FOR [Id];

    -- 9) Réajouter la FK
    IF OBJECT_ID('LignesCommandes', 'U') IS NOT NULL AND COL_LENGTH('LignesCommandes','UniteStatistique') IS NOT NULL
        ALTER TABLE [LignesCommandes] ADD CONSTRAINT [FK_LignesCommandes_UniteStatistiques_UniteStatistique]
            FOREIGN KEY ([UniteStatistique]) REFERENCES [UniteStatistiques]([Code]);

    COMMIT TRANSACTION;
    PRINT 'UniteStatistiques : Id est maintenant la première colonne, PK sur Id, index unique sur Code.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    DECLARE @Msg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(N'Erreur: %s', 16, 1, @Msg);
END CATCH
GO

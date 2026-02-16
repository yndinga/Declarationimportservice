-- =============================================================================
-- Script à exécuter manuellement dans SSMS (ou sqlcmd) sur la base MS_DECLARATION.
-- Applique : PK sur Id (plus sur Code), Code en unique, Id en PREMIÈRE colonne,
-- DEFAULT NEWID() sur Id pour toutes les tables référentiel.
-- Gère l'état actuel : tables avec PK sur Code et Id NULL.
--
-- Si le script échoue (ex. sur Incoterms), exécuter FixUniteStatistiquesIdFirst.sql
-- pour corriger uniquement UniteStatistiques (Id en premier).
-- =============================================================================
SET NOCOUNT ON;
USE [MS_DECLARATION];
GO
BEGIN TRANSACTION;

BEGIN TRY
    -- ========== 1. Supprimer toutes les FK qui pointent vers les tables référentiel ==========
    IF OBJECT_ID('FK_LignesCommandes_Pays_PaysOrigne', 'F') IS NOT NULL ALTER TABLE [LignesCommandes] DROP CONSTRAINT [FK_LignesCommandes_Pays_PaysOrigne];
    IF OBJECT_ID('FK_LignesCommandes_UniteStatistiques_UniteStatistique', 'F') IS NOT NULL ALTER TABLE [LignesCommandes] DROP CONSTRAINT [FK_LignesCommandes_UniteStatistiques_UniteStatistique];
    IF OBJECT_ID('FK_Commandes_Pays_PaysDestination', 'F') IS NOT NULL ALTER TABLE [Commandes] DROP CONSTRAINT [FK_Commandes_Pays_PaysDestination];
    IF OBJECT_ID('FK_Commandes_Pays_PaysDebarquement', 'F') IS NOT NULL ALTER TABLE [Commandes] DROP CONSTRAINT [FK_Commandes_Pays_PaysDebarquement];
    IF OBJECT_ID('FK_Commandes_Pays_PaysProvenance', 'F') IS NOT NULL ALTER TABLE [Commandes] DROP CONSTRAINT [FK_Commandes_Pays_PaysProvenance];
    IF OBJECT_ID('FK_Commandes_Incoterms_Incoterm', 'F') IS NOT NULL ALTER TABLE [Commandes] DROP CONSTRAINT [FK_Commandes_Incoterms_Incoterm];
    IF OBJECT_ID('FK_Commandes_Devises_Devise', 'F') IS NOT NULL ALTER TABLE [Commandes] DROP CONSTRAINT [FK_Commandes_Devises_Devise];
    IF OBJECT_ID('FK_Commandes_BureauxDedouanements_BureauDedouanement', 'F') IS NOT NULL ALTER TABLE [Commandes] DROP CONSTRAINT [FK_Commandes_BureauxDedouanements_BureauDedouanement];
    IF OBJECT_ID('FK_Commandes_BureauxDouanes_BureauDouane', 'F') IS NOT NULL ALTER TABLE [Commandes] DROP CONSTRAINT [FK_Commandes_BureauxDouanes_BureauDouane];
    IF OBJECT_ID('FK_Dossiers_Pays_ExportateurPays', 'F') IS NOT NULL ALTER TABLE [Dossiers] DROP CONSTRAINT [FK_Dossiers_Pays_ExportateurPays];
    IF OBJECT_ID('FK_Dossiers_Pays_ImportateurPays', 'F') IS NOT NULL ALTER TABLE [Dossiers] DROP CONSTRAINT [FK_Dossiers_Pays_ImportateurPays];
    IF OBJECT_ID('FK_Dossiers_Modules_Module', 'F') IS NOT NULL ALTER TABLE [Dossiers] DROP CONSTRAINT [FK_Dossiers_Modules_Module];
    IF OBJECT_ID('FK_Dossiers_Departements_Departement', 'F') IS NOT NULL ALTER TABLE [Dossiers] DROP CONSTRAINT [FK_Dossiers_Departements_Departement];
    IF OBJECT_ID('FK_IncotermsModules_Incoterms_IncotermId', 'F') IS NOT NULL ALTER TABLE [IncotermsModules] DROP CONSTRAINT [FK_IncotermsModules_Incoterms_IncotermId];
    IF OBJECT_ID('FK_IncotermsModules_Modules_ModuleId', 'F') IS NOT NULL ALTER TABLE [IncotermsModules] DROP CONSTRAINT [FK_IncotermsModules_Modules_ModuleId];
    IF OBJECT_ID('FK_BureauxDedouanements_Modules_ModuleId', 'F') IS NOT NULL ALTER TABLE [BureauxDedouanements] DROP CONSTRAINT [FK_BureauxDedouanements_Modules_ModuleId];
    IF OBJECT_ID('FK_BureauxDouanes_Modules_ModuleId', 'F') IS NOT NULL ALTER TABLE [BureauxDouanes] DROP CONSTRAINT [FK_BureauxDouanes_Modules_ModuleId];
    IF OBJECT_ID('FK_Aeroports_Pays_PaysId', 'F') IS NOT NULL ALTER TABLE [Aeroports] DROP CONSTRAINT [FK_Aeroports_Pays_PaysId];
    IF OBJECT_ID('FK_Ports_Pays_PaysId', 'F') IS NOT NULL ALTER TABLE [Ports] DROP CONSTRAINT [FK_Ports_Pays_PaysId];

    -- ========== 2. UniteStatistiques : Id EN PREMIÈRE colonne, PK sur Id ==========
    IF OBJECT_ID('UniteStatistiques', 'U') IS NOT NULL
    BEGIN
        UPDATE [UniteStatistiques] SET Id = NEWID() WHERE Id IS NULL;
        IF COL_LENGTH('UniteStatistiques','Id') IS NOT NULL ALTER TABLE [UniteStatistiques] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
        IF OBJECT_ID('PK_UniteStatistiques', 'PK') IS NOT NULL ALTER TABLE [UniteStatistiques] DROP CONSTRAINT [PK_UniteStatistiques];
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
        INSERT INTO [UniteStatistiques_new] (Id, Code, Nom, Actif, CreerLe, ModifierLe, CreerPar, ModifierPar)
        SELECT Id, Code, Nom, ISNULL(Actif, 1), ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar FROM [UniteStatistiques];
        DROP TABLE [UniteStatistiques];
        EXEC sp_rename 'UniteStatistiques_new', 'UniteStatistiques';
        EXEC sp_rename 'PK_UniteStatistiques_new', 'PK_UniteStatistiques', 'OBJECT';
        CREATE UNIQUE INDEX [IX_UniteStatistiques_Code] ON [UniteStatistiques] ([Code]);
        IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID('UniteStatistiques') AND c.name = 'Id')
            ALTER TABLE [UniteStatistiques] ADD CONSTRAINT [DF_UniteStatistiques_Id] DEFAULT NEWID() FOR [Id];
    END

    -- ========== 3. Incoterms : Id + IncotermsModules + supprimer ModuleId ==========
    IF OBJECT_ID('Incoterms', 'U') IS NOT NULL
    BEGIN
        UPDATE [Incoterms] SET Id = NEWID() WHERE Id IS NULL;
        IF COL_LENGTH('Incoterms','Id') IS NOT NULL ALTER TABLE [Incoterms] ALTER COLUMN [Id] uniqueidentifier NOT NULL;

        IF OBJECT_ID('IncotermsModules', 'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[IncotermsModules] (
                [Id] uniqueidentifier NOT NULL,
                [ModuleId] uniqueidentifier NOT NULL,
                [IncotermId] uniqueidentifier NOT NULL,
                [CreerLe] datetime2(0) NOT NULL,
                [ModifierLe] datetime2(0) NOT NULL,
                [CreerPar] nvarchar(max) NULL,
                [ModifierPar] nvarchar(max) NULL,
                CONSTRAINT [PK_IncotermsModules] PRIMARY KEY ([Id])
            );
            CREATE INDEX [IX_IncotermsModules_IncotermId] ON [IncotermsModules] ([IncotermId]);
            CREATE INDEX [IX_IncotermsModules_ModuleId] ON [IncotermsModules] ([ModuleId]);
        END
        IF COL_LENGTH('Incoterms','ModuleId') IS NOT NULL
        BEGIN
            INSERT INTO [IncotermsModules] (Id, ModuleId, IncotermId, CreerLe, ModifierLe, CreerPar, ModifierPar)
            SELECT NEWID(), ModuleId, Id, ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar
            FROM [Incoterms] WHERE ModuleId IS NOT NULL
            AND NOT EXISTS (SELECT 1 FROM [IncotermsModules] im WHERE im.IncotermId = [Incoterms].Id AND im.ModuleId = [Incoterms].ModuleId);
            ALTER TABLE [Incoterms] DROP COLUMN [ModuleId];
        END

        IF OBJECT_ID('PK_Incoterms', 'PK') IS NOT NULL ALTER TABLE [Incoterms] DROP CONSTRAINT [PK_Incoterms];
        CREATE TABLE [dbo].[Incoterms_new] (
            [Id] uniqueidentifier NOT NULL,
            [Code] nvarchar(10) NOT NULL,
            [Description] nvarchar(100) NOT NULL,
            [Actif] bit NOT NULL,
            [CreerLe] datetime2(0) NOT NULL,
            [ModifierLe] datetime2(0) NOT NULL,
            [CreerPar] nvarchar(max) NULL,
            [ModifierPar] nvarchar(max) NULL,
            CONSTRAINT [PK_Incoterms_new] PRIMARY KEY ([Id])
        );
        INSERT INTO [Incoterms_new] (Id, Code, Description, Actif, CreerLe, ModifierLe, CreerPar, ModifierPar)
        SELECT Id, Code, Description, ISNULL(Actif, 1), ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar FROM [Incoterms];
        DROP TABLE [Incoterms];
        EXEC sp_rename 'Incoterms_new', 'Incoterms';
        EXEC sp_rename 'PK_Incoterms_new', 'PK_Incoterms', 'OBJECT';
        CREATE UNIQUE INDEX [IX_Incoterms_Code] ON [Incoterms] ([Code]);
        IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID('Incoterms') AND c.name = 'Id')
            ALTER TABLE [Incoterms] ADD CONSTRAINT [DF_Incoterms_Id] DEFAULT NEWID() FOR [Id];
    END

    -- ========== 4. Autres tables référentiel (Id premier, PK Id, unique Code, default Id) ==========
    -- Devises
    IF OBJECT_ID('Devises', 'U') IS NOT NULL
    BEGIN
        UPDATE [Devises] SET Id = NEWID() WHERE Id IS NULL;
        IF COL_LENGTH('Devises','Id') IS NOT NULL ALTER TABLE [Devises] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
        IF OBJECT_ID('PK_Devises', 'PK') IS NOT NULL ALTER TABLE [Devises] DROP CONSTRAINT [PK_Devises];
        CREATE TABLE [dbo].[Devises_new] ([Id] uniqueidentifier NOT NULL, [Code] nvarchar(3) NOT NULL, [Nom] nvarchar(100) NOT NULL, [Actif] bit NOT NULL, [CreerLe] datetime2(0) NOT NULL, [ModifierLe] datetime2(0) NOT NULL, [CreerPar] nvarchar(max) NULL, [ModifierPar] nvarchar(max) NULL, CONSTRAINT [PK_Devises_new] PRIMARY KEY ([Id]));
        INSERT INTO [Devises_new] SELECT Id, Code, Nom, ISNULL(Actif, 1), ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar FROM [Devises];
        DROP TABLE [Devises];
        EXEC sp_rename 'Devises_new', 'Devises';
        EXEC sp_rename 'PK_Devises_new', 'PK_Devises', 'OBJECT';
        CREATE UNIQUE INDEX [IX_Devises_Code] ON [Devises] ([Code]);
        IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID('Devises') AND c.name = 'Id')
            ALTER TABLE [Devises] ADD CONSTRAINT [DF_Devises_Id] DEFAULT NEWID() FOR [Id];
    END

    -- Modules
    IF OBJECT_ID('Modules', 'U') IS NOT NULL
    BEGIN
        UPDATE [Modules] SET Id = NEWID() WHERE Id IS NULL;
        IF COL_LENGTH('Modules','Id') IS NOT NULL ALTER TABLE [Modules] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
        IF OBJECT_ID('PK_Modules', 'PK') IS NOT NULL ALTER TABLE [Modules] DROP CONSTRAINT [PK_Modules];
        CREATE TABLE [dbo].[Modules_new] ([Id] uniqueidentifier NOT NULL, [Code] nvarchar(3) NOT NULL, [Nom] nvarchar(100) NOT NULL, [Actif] bit NOT NULL, [CreerLe] datetime2(0) NOT NULL, [ModifierLe] datetime2(0) NOT NULL, [CreerPar] nvarchar(max) NULL, [ModifierPar] nvarchar(max) NULL, CONSTRAINT [PK_Modules_new] PRIMARY KEY ([Id]));
        INSERT INTO [Modules_new] SELECT Id, Code, Nom, ISNULL(Actif, 1), ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar FROM [Modules];
        DROP TABLE [Modules];
        EXEC sp_rename 'Modules_new', 'Modules';
        EXEC sp_rename 'PK_Modules_new', 'PK_Modules', 'OBJECT';
        CREATE UNIQUE INDEX [IX_Modules_Code] ON [Modules] ([Code]);
        IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID('Modules') AND c.name = 'Id')
            ALTER TABLE [Modules] ADD CONSTRAINT [DF_Modules_Id] DEFAULT NEWID() FOR [Id];
    END

    -- BureauxDedouanements ou BureauxDouanes (on normalise en BureauxDouanes)
    DECLARE @BureauTable SYSNAME = CASE WHEN OBJECT_ID('BureauxDouanes', 'U') IS NOT NULL THEN 'BureauxDouanes' ELSE 'BureauxDedouanements' END;
    IF OBJECT_ID(@BureauTable, 'U') IS NOT NULL
    BEGIN
        EXEC('UPDATE [' + @BureauTable + '] SET Id = NEWID() WHERE Id IS NULL');
        EXEC('IF COL_LENGTH(''' + @BureauTable + ''',''Id'') IS NOT NULL ALTER TABLE [' + @BureauTable + '] ALTER COLUMN [Id] uniqueidentifier NOT NULL');
        EXEC('IF OBJECT_ID(''PK_' + @BureauTable + ''', ''PK'') IS NOT NULL ALTER TABLE [' + @BureauTable + '] DROP CONSTRAINT [PK_' + @BureauTable + ']');
        EXEC('CREATE TABLE [dbo].[BureauxDouanes_new] ([Id] uniqueidentifier NOT NULL, [Code] nvarchar(10) NOT NULL, [Description] nvarchar(255) NOT NULL, [ModuleId] uniqueidentifier NULL, [Actif] bit NOT NULL, [CreerLe] datetime2(0) NOT NULL, [ModifierLe] datetime2(0) NOT NULL, [CreerPar] nvarchar(max) NULL, [ModifierPar] nvarchar(max) NULL, CONSTRAINT [PK_BureauxDouanes_new] PRIMARY KEY ([Id]))');
        EXEC('INSERT INTO [BureauxDouanes_new] (Id, Code, Description, ModuleId, Actif, CreerLe, ModifierLe, CreerPar, ModifierPar) SELECT Id, Code, Description, ModuleId, ISNULL(Actif, 1), ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar FROM [' + @BureauTable + ']');
        EXEC('DROP TABLE [' + @BureauTable + ']');
        EXEC sp_rename 'BureauxDouanes_new', 'BureauxDouanes';
        EXEC sp_rename 'PK_BureauxDouanes_new', 'PK_BureauxDouanes', 'OBJECT';
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('BureauxDouanes') AND name = 'IX_BureauxDouanes_Code')
            CREATE UNIQUE INDEX [IX_BureauxDouanes_Code] ON [BureauxDouanes] ([Code]);
        IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID('BureauxDouanes') AND c.name = 'Id')
            ALTER TABLE [BureauxDouanes] ADD CONSTRAINT [DF_BureauxDouanes_Id] DEFAULT NEWID() FOR [Id];
    END

    -- Renommer colonne Commandes.BureauDedouanement -> BureauDouane si elle existe encore
    IF COL_LENGTH('Commandes', 'BureauDedouanement') IS NOT NULL
    BEGIN
        EXEC sp_rename 'Commandes.BureauDedouanement', 'BureauDouane', 'COLUMN';
    END

    -- Corridors
    IF OBJECT_ID('Corridors', 'U') IS NOT NULL
    BEGIN
        UPDATE [Corridors] SET Id = NEWID() WHERE Id IS NULL;
        IF COL_LENGTH('Corridors','Id') IS NOT NULL ALTER TABLE [Corridors] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
        IF OBJECT_ID('PK_Corridors', 'PK') IS NOT NULL ALTER TABLE [Corridors] DROP CONSTRAINT [PK_Corridors];
        CREATE TABLE [dbo].[Corridors_new] ([Id] uniqueidentifier NOT NULL, [Code] nvarchar(20) NOT NULL, [Nom] nvarchar(100) NOT NULL, [Actif] bit NOT NULL, [CreerLe] datetime2(0) NOT NULL, [ModifierLe] datetime2(0) NOT NULL, [CreerPar] nvarchar(max) NULL, [ModifierPar] nvarchar(max) NULL, CONSTRAINT [PK_Corridors_new] PRIMARY KEY ([Id]));
        INSERT INTO [Corridors_new] SELECT Id, Code, Nom, ISNULL(Actif, 1), ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar FROM [Corridors];
        DROP TABLE [Corridors];
        EXEC sp_rename 'Corridors_new', 'Corridors';
        EXEC sp_rename 'PK_Corridors_new', 'PK_Corridors', 'OBJECT';
        CREATE UNIQUE INDEX [IX_Corridors_Code] ON [Corridors] ([Code]);
        IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID('Corridors') AND c.name = 'Id')
            ALTER TABLE [Corridors] ADD CONSTRAINT [DF_Corridors_Id] DEFAULT NEWID() FOR [Id];
    END

    -- Routes, RoutesNationales, TypeTransports (Id, Code, Nom, Actif, audit — ajouter colonnes manquantes)
    DECLARE @SimpleTables TABLE (Nom SYSNAME, CodeLen INT);
    INSERT INTO @SimpleTables VALUES ('Routes', 20), ('RoutesNationales', 20), ('TypeTransports', 20);
    DECLARE @Tn SYSNAME, @CodeLen INT, @Sql2 NVARCHAR(MAX);
    DECLARE cur2 CURSOR LOCAL FAST_FORWARD FOR SELECT Nom, CodeLen FROM @SimpleTables;
    OPEN cur2;
    FETCH NEXT FROM cur2 INTO @Tn, @CodeLen;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF OBJECT_ID(@Tn, 'U') IS NOT NULL AND COL_LENGTH(@Tn, 'Id') IS NOT NULL AND COL_LENGTH(@Tn, 'Code') IS NOT NULL
        BEGIN
            -- Ajouter colonnes manquantes
            SET @Sql2 = N'IF COL_LENGTH(''' + @Tn + ''',''Nom'') IS NULL ALTER TABLE [' + @Tn + '] ADD [Nom] nvarchar(100) NULL';
            EXEC sp_executesql @Sql2;
            SET @Sql2 = N'IF COL_LENGTH(''' + @Tn + ''',''Actif'') IS NULL ALTER TABLE [' + @Tn + '] ADD [Actif] bit NULL; UPDATE [' + @Tn + '] SET [Actif] = 1';
            EXEC sp_executesql @Sql2;
            SET @Sql2 = N'IF COL_LENGTH(''' + @Tn + ''',''CreerLe'') IS NULL ALTER TABLE [' + @Tn + '] ADD [CreerLe] datetime2(0) NULL; UPDATE [' + @Tn + '] SET [CreerLe] = GETUTCDATE()';
            EXEC sp_executesql @Sql2;
            SET @Sql2 = N'IF COL_LENGTH(''' + @Tn + ''',''ModifierLe'') IS NULL ALTER TABLE [' + @Tn + '] ADD [ModifierLe] datetime2(0) NULL; UPDATE [' + @Tn + '] SET [ModifierLe] = GETUTCDATE()';
            EXEC sp_executesql @Sql2;
            SET @Sql2 = N'IF COL_LENGTH(''' + @Tn + ''',''CreerPar'') IS NULL ALTER TABLE [' + @Tn + '] ADD [CreerPar] nvarchar(max) NULL';
            EXEC sp_executesql @Sql2;
            SET @Sql2 = N'IF COL_LENGTH(''' + @Tn + ''',''ModifierPar'') IS NULL ALTER TABLE [' + @Tn + '] ADD [ModifierPar] nvarchar(max) NULL';
            EXEC sp_executesql @Sql2;

            SET @Sql2 = N'UPDATE [' + @Tn + '] SET Id = NEWID() WHERE Id IS NULL; ALTER TABLE [' + @Tn + '] ALTER COLUMN [Id] uniqueidentifier NOT NULL;';
            EXEC sp_executesql @Sql2;
            SET @Sql2 = N'IF OBJECT_ID(''PK_' + @Tn + ''', ''PK'') IS NOT NULL ALTER TABLE [' + @Tn + '] DROP CONSTRAINT [PK_' + @Tn + '];';
            EXEC sp_executesql @Sql2;
            SET @Sql2 = N'CREATE TABLE [dbo].[' + @Tn + '_new] ([Id] uniqueidentifier NOT NULL, [Code] nvarchar(' + CAST(@CodeLen AS VARCHAR(5)) + ') NOT NULL, [Nom] nvarchar(100) NOT NULL, [Actif] bit NOT NULL, [CreerLe] datetime2(0) NOT NULL, [ModifierLe] datetime2(0) NOT NULL, [CreerPar] nvarchar(max) NULL, [ModifierPar] nvarchar(max) NULL, CONSTRAINT [PK_' + @Tn + '_new] PRIMARY KEY ([Id]));';
            EXEC sp_executesql @Sql2;
            SET @Sql2 = N'INSERT INTO [' + @Tn + '_new] SELECT Id, Code, ISNULL(Nom,''''), ISNULL(Actif, 1), ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar FROM [' + @Tn + ']; DROP TABLE [' + @Tn + ']; EXEC sp_rename ''' + @Tn + '_new'', ''' + @Tn + '''; EXEC sp_rename ''PK_' + @Tn + '_new'', ''PK_' + @Tn + ''', ''OBJECT'';';
            EXEC sp_executesql @Sql2;
            SET @Sql2 = N'IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(''' + @Tn + ''') AND name = ''IX_' + @Tn + '_Code'') CREATE UNIQUE INDEX [IX_' + @Tn + '_Code] ON [' + @Tn + '] ([Code]);';
            EXEC sp_executesql @Sql2;
            SET @Sql2 = N'IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID(''' + @Tn + ''') AND c.name = ''Id'') ALTER TABLE [' + @Tn + '] ADD CONSTRAINT [DF_' + @Tn + '_Id] DEFAULT NEWID() FOR [Id];';
            EXEC sp_executesql @Sql2;
        END
        FETCH NEXT FROM cur2 INTO @Tn, @CodeLen;
    END
    CLOSE cur2;
    DEALLOCATE cur2;

    -- Section (colonnes Code, Description ou Nom, Actif, audit — ajouter colonnes manquantes avant copie)
    IF OBJECT_ID('Section', 'U') IS NOT NULL AND COL_LENGTH('Section','Id') IS NOT NULL
    BEGIN
        IF COL_LENGTH('Section','Description') IS NULL AND COL_LENGTH('Section','Nom') IS NOT NULL EXEC('ALTER TABLE [Section] ADD [Description] nvarchar(100) NULL; UPDATE [Section] SET [Description] = [Nom]');
        IF COL_LENGTH('Section','Description') IS NULL EXEC('ALTER TABLE [Section] ADD [Description] nvarchar(100) NULL');
        IF COL_LENGTH('Section','Actif') IS NULL EXEC('ALTER TABLE [Section] ADD [Actif] bit NULL; UPDATE [Section] SET [Actif] = 1');
        IF COL_LENGTH('Section','CreerLe') IS NULL EXEC('ALTER TABLE [Section] ADD [CreerLe] datetime2(0) NULL; UPDATE [Section] SET [CreerLe] = GETUTCDATE()');
        IF COL_LENGTH('Section','ModifierLe') IS NULL EXEC('ALTER TABLE [Section] ADD [ModifierLe] datetime2(0) NULL; UPDATE [Section] SET [ModifierLe] = GETUTCDATE()');
        IF COL_LENGTH('Section','CreerPar') IS NULL EXEC('ALTER TABLE [Section] ADD [CreerPar] nvarchar(max) NULL');
        IF COL_LENGTH('Section','ModifierPar') IS NULL EXEC('ALTER TABLE [Section] ADD [ModifierPar] nvarchar(max) NULL');

        UPDATE [Section] SET Id = NEWID() WHERE Id IS NULL;
        ALTER TABLE [Section] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
        IF OBJECT_ID('PK_Section', 'PK') IS NOT NULL ALTER TABLE [Section] DROP CONSTRAINT [PK_Section];
        IF OBJECT_ID('Section_new', 'U') IS NOT NULL DROP TABLE [Section_new];
        CREATE TABLE [dbo].[Section_new] ([Id] uniqueidentifier NOT NULL, [Code] nvarchar(20) NOT NULL, [Description] nvarchar(100) NOT NULL, [Actif] bit NOT NULL, [CreerLe] datetime2(0) NOT NULL, [ModifierLe] datetime2(0) NOT NULL, [CreerPar] nvarchar(max) NULL, [ModifierPar] nvarchar(max) NULL, CONSTRAINT [PK_Section_new] PRIMARY KEY ([Id]));
        INSERT INTO [Section_new] SELECT Id, Code, ISNULL(Description, ''), ISNULL(Actif, 1), ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar FROM [Section];
        DROP TABLE [Section];
        EXEC sp_rename 'Section_new', 'Section';
        EXEC sp_rename 'PK_Section_new', 'PK_Section', 'OBJECT';
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('Section') AND name = 'IX_Section_Code') CREATE UNIQUE INDEX [IX_Section_Code] ON [Section] ([Code]);
        IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID('Section') AND c.name = 'Id')
            ALTER TABLE [Section] ADD CONSTRAINT [DF_Section_Id] DEFAULT NEWID() FOR [Id];
    END

    -- UniteDeChargements (colonnes Code, Nom, Actif, audit — ajouter colonnes manquantes avant copie)
    IF OBJECT_ID('UniteDeChargements', 'U') IS NOT NULL
    BEGIN
        IF COL_LENGTH('UniteDeChargements','Nom') IS NULL EXEC('ALTER TABLE [UniteDeChargements] ADD [Nom] nvarchar(100) NULL');
        IF COL_LENGTH('UniteDeChargements','Actif') IS NULL EXEC('ALTER TABLE [UniteDeChargements] ADD [Actif] bit NULL');
        IF COL_LENGTH('UniteDeChargements','Active') IS NOT NULL EXEC('UPDATE [UniteDeChargements] SET [Actif] = COALESCE([Active], 1) WHERE [Actif] IS NULL');
        EXEC('UPDATE [UniteDeChargements] SET [Actif] = 1 WHERE [Actif] IS NULL');
        IF COL_LENGTH('UniteDeChargements','CreerLe') IS NULL EXEC('ALTER TABLE [UniteDeChargements] ADD [CreerLe] datetime2(0) NULL; UPDATE [UniteDeChargements] SET [CreerLe] = GETUTCDATE()');
        IF COL_LENGTH('UniteDeChargements','ModifierLe') IS NULL EXEC('ALTER TABLE [UniteDeChargements] ADD [ModifierLe] datetime2(0) NULL; UPDATE [UniteDeChargements] SET [ModifierLe] = GETUTCDATE()');
        IF COL_LENGTH('UniteDeChargements','CreerPar') IS NULL EXEC('ALTER TABLE [UniteDeChargements] ADD [CreerPar] nvarchar(max) NULL');
        IF COL_LENGTH('UniteDeChargements','ModifierPar') IS NULL EXEC('ALTER TABLE [UniteDeChargements] ADD [ModifierPar] nvarchar(max) NULL');

        UPDATE [UniteDeChargements] SET Id = NEWID() WHERE Id IS NULL;
        IF COL_LENGTH('UniteDeChargements','Id') IS NOT NULL ALTER TABLE [UniteDeChargements] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
        IF OBJECT_ID('PK_UniteDeChargements', 'PK') IS NOT NULL ALTER TABLE [UniteDeChargements] DROP CONSTRAINT [PK_UniteDeChargements];
        IF OBJECT_ID('UniteDeChargements_new', 'U') IS NOT NULL DROP TABLE [UniteDeChargements_new];
        CREATE TABLE [dbo].[UniteDeChargements_new] ([Id] uniqueidentifier NOT NULL, [Code] nvarchar(20) NOT NULL, [Nom] nvarchar(100) NOT NULL, [Actif] bit NOT NULL, [CreerLe] datetime2(0) NOT NULL, [ModifierLe] datetime2(0) NOT NULL, [CreerPar] nvarchar(max) NULL, [ModifierPar] nvarchar(max) NULL, CONSTRAINT [PK_UniteDeChargements_new] PRIMARY KEY ([Id]));
        INSERT INTO [UniteDeChargements_new] SELECT Id, Code, ISNULL(Nom,''), ISNULL(Actif, 1), ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar FROM [UniteDeChargements];
        DROP TABLE [UniteDeChargements];
        EXEC sp_rename 'UniteDeChargements_new', 'UniteDeChargements';
        EXEC sp_rename 'PK_UniteDeChargements_new', 'PK_UniteDeChargements', 'OBJECT';
        CREATE UNIQUE INDEX [IX_UniteDeChargements_Code] ON [UniteDeChargements] ([Code]);
        IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID('UniteDeChargements') AND c.name = 'Id')
            ALTER TABLE [UniteDeChargements] ADD CONSTRAINT [DF_UniteDeChargements_Id] DEFAULT NEWID() FOR [Id];
    END

    -- Aeroports (avec PaysId)
    IF OBJECT_ID('Aeroports', 'U') IS NOT NULL
    BEGIN
        UPDATE [Aeroports] SET Id = NEWID() WHERE Id IS NULL;
        IF COL_LENGTH('Aeroports','Id') IS NOT NULL ALTER TABLE [Aeroports] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
        IF OBJECT_ID('PK_Aeroports', 'PK') IS NOT NULL ALTER TABLE [Aeroports] DROP CONSTRAINT [PK_Aeroports];
        CREATE TABLE [dbo].[Aeroports_new] ([Id] uniqueidentifier NOT NULL, [Code] nvarchar(20) NOT NULL, [Nom] nvarchar(100) NOT NULL, [PaysId] uniqueidentifier NULL, [Actif] bit NOT NULL, [CreerLe] datetime2(0) NOT NULL, [ModifierLe] datetime2(0) NOT NULL, [CreerPar] nvarchar(max) NULL, [ModifierPar] nvarchar(max) NULL, CONSTRAINT [PK_Aeroports_new] PRIMARY KEY ([Id]));
        INSERT INTO [Aeroports_new] SELECT Id, Code, Nom, PaysId, ISNULL(Actif, 1), ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar FROM [Aeroports];
        DROP TABLE [Aeroports];
        EXEC sp_rename 'Aeroports_new', 'Aeroports';
        EXEC sp_rename 'PK_Aeroports_new', 'PK_Aeroports', 'OBJECT';
        CREATE UNIQUE INDEX [IX_Aeroports_Code] ON [Aeroports] ([Code]);
        IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID('Aeroports') AND c.name = 'Id')
            ALTER TABLE [Aeroports] ADD CONSTRAINT [DF_Aeroports_Id] DEFAULT NEWID() FOR [Id];
    END

    -- Ports (avec PaysId, Type)
    IF OBJECT_ID('Ports', 'U') IS NOT NULL
    BEGIN
        UPDATE [Ports] SET Id = NEWID() WHERE Id IS NULL;
        IF COL_LENGTH('Ports','Id') IS NOT NULL ALTER TABLE [Ports] ALTER COLUMN [Id] uniqueidentifier NOT NULL;
        IF OBJECT_ID('PK_Ports', 'PK') IS NOT NULL ALTER TABLE [Ports] DROP CONSTRAINT [PK_Ports];
        CREATE TABLE [dbo].[Ports_new] ([Id] uniqueidentifier NOT NULL, [Code] nvarchar(20) NOT NULL, [Nom] nvarchar(max) NOT NULL, [PaysId] uniqueidentifier NULL, [Actif] bit NOT NULL, [Type] nvarchar(2) NULL, [CreerLe] datetime2(0) NOT NULL, [ModifierLe] datetime2(0) NOT NULL, [CreerPar] nvarchar(max) NULL, [ModifierPar] nvarchar(max) NULL, CONSTRAINT [PK_Ports_new] PRIMARY KEY ([Id]));
        INSERT INTO [Ports_new] SELECT Id, Code, Nom, PaysId, ISNULL(Actif, 1), Type, ISNULL(CreerLe, GETUTCDATE()), ISNULL(ModifierLe, GETUTCDATE()), CreerPar, ModifierPar FROM [Ports];
        DROP TABLE [Ports];
        EXEC sp_rename 'Ports_new', 'Ports';
        EXEC sp_rename 'PK_Ports_new', 'PK_Ports', 'OBJECT';
        CREATE UNIQUE INDEX [IX_Ports_Code] ON [Ports] ([Code]);
        IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID('Ports') AND c.name = 'Id')
            ALTER TABLE [Ports] ADD CONSTRAINT [DF_Ports_Id] DEFAULT NEWID() FOR [Id];
    END

    -- ========== 4. DEFAULT NEWID() sur Id pour les tables déjà en PK Id (Pays, Departements, etc.) ==========
    DECLARE @Tables TABLE (Nom SYSNAME);
    INSERT INTO @Tables (Nom) VALUES ('Pays'),('Departements'),('Aeroports'),('Ports'),('CategoriesTarifaires'),('ChapitreTariffaires'),('DivisionTariffaires'),('PositionTariffaires'),('Routes'),('RoutesNationales'),('Section'),('SectionTariffaires'),('Troncons'),('TypeTransports'),('UniteDeChargements'),('CarnetAdresses'),('TauxDeChanges'),('IncotermsModules');

    DECLARE @T SYSNAME, @Sql NVARCHAR(500);
    DECLARE cur CURSOR LOCAL FAST_FORWARD FOR SELECT Nom FROM @Tables;
    OPEN cur;
    FETCH NEXT FROM cur INTO @T;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF OBJECT_ID(@T, 'U') IS NOT NULL AND COL_LENGTH(@T, 'Id') IS NOT NULL
        BEGIN
            SET @Sql = N'IF NOT EXISTS (SELECT 1 FROM sys.default_constraints dc INNER JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id WHERE dc.parent_object_id = OBJECT_ID(''' + @T + ''') AND c.name = ''Id'') ALTER TABLE [' + @T + '] ADD CONSTRAINT [DF_' + @T + '_Id] DEFAULT NEWID() FOR [Id]';
            EXEC sp_executesql @Sql;
        END
        FETCH NEXT FROM cur INTO @T;
    END
    CLOSE cur;
    DEALLOCATE cur;

    -- ========== 6. Réajouter les clés étrangères ==========
    IF OBJECT_ID('Dossiers', 'U') IS NOT NULL
    BEGIN
        IF COL_LENGTH('Dossiers','Departement') IS NOT NULL AND OBJECT_ID('FK_Dossiers_Departements_Departement', 'F') IS NULL EXEC('ALTER TABLE [Dossiers] ADD CONSTRAINT [FK_Dossiers_Departements_Departement] FOREIGN KEY ([Departement]) REFERENCES [Departements]([Code])');
        IF COL_LENGTH('Dossiers','Module') IS NOT NULL AND OBJECT_ID('FK_Dossiers_Modules_Module', 'F') IS NULL EXEC('ALTER TABLE [Dossiers] ADD CONSTRAINT [FK_Dossiers_Modules_Module] FOREIGN KEY ([Module]) REFERENCES [Modules]([Code])');
        IF COL_LENGTH('Dossiers','ImportateurPays') IS NOT NULL AND OBJECT_ID('FK_Dossiers_Pays_ImportateurPays', 'F') IS NULL EXEC('ALTER TABLE [Dossiers] ADD CONSTRAINT [FK_Dossiers_Pays_ImportateurPays] FOREIGN KEY ([ImportateurPays]) REFERENCES [Pays]([Code])');
        IF COL_LENGTH('Dossiers','ExportateurPays') IS NOT NULL AND OBJECT_ID('FK_Dossiers_Pays_ExportateurPays', 'F') IS NULL EXEC('ALTER TABLE [Dossiers] ADD CONSTRAINT [FK_Dossiers_Pays_ExportateurPays] FOREIGN KEY ([ExportateurPays]) REFERENCES [Pays]([Code])');
    END
    IF OBJECT_ID('Commandes', 'U') IS NOT NULL
    BEGIN
        IF COL_LENGTH('Commandes','BureauDouane') IS NOT NULL AND OBJECT_ID('BureauxDouanes', 'U') IS NOT NULL AND OBJECT_ID('FK_Commandes_BureauxDouanes_BureauDouane', 'F') IS NULL EXEC('ALTER TABLE [Commandes] ADD CONSTRAINT [FK_Commandes_BureauxDouanes_BureauDouane] FOREIGN KEY ([BureauDouane]) REFERENCES [BureauxDouanes]([Code])');
        IF COL_LENGTH('Commandes','Devise') IS NOT NULL AND OBJECT_ID('FK_Commandes_Devises_Devise', 'F') IS NULL EXEC('ALTER TABLE [Commandes] ADD CONSTRAINT [FK_Commandes_Devises_Devise] FOREIGN KEY ([Devise]) REFERENCES [Devises]([Code])');
        IF COL_LENGTH('Commandes','Incoterm') IS NOT NULL AND OBJECT_ID('FK_Commandes_Incoterms_Incoterm', 'F') IS NULL EXEC('ALTER TABLE [Commandes] ADD CONSTRAINT [FK_Commandes_Incoterms_Incoterm] FOREIGN KEY ([Incoterm]) REFERENCES [Incoterms]([Code])');
        IF COL_LENGTH('Commandes','PaysProvenance') IS NOT NULL AND OBJECT_ID('FK_Commandes_Pays_PaysProvenance', 'F') IS NULL EXEC('ALTER TABLE [Commandes] ADD CONSTRAINT [FK_Commandes_Pays_PaysProvenance] FOREIGN KEY ([PaysProvenance]) REFERENCES [Pays]([Code])');
        IF COL_LENGTH('Commandes','PaysDebarquement') IS NOT NULL AND OBJECT_ID('FK_Commandes_Pays_PaysDebarquement', 'F') IS NULL EXEC('ALTER TABLE [Commandes] ADD CONSTRAINT [FK_Commandes_Pays_PaysDebarquement] FOREIGN KEY ([PaysDebarquement]) REFERENCES [Pays]([Code])');
        IF COL_LENGTH('Commandes','PaysDestination') IS NOT NULL AND OBJECT_ID('FK_Commandes_Pays_PaysDestination', 'F') IS NULL EXEC('ALTER TABLE [Commandes] ADD CONSTRAINT [FK_Commandes_Pays_PaysDestination] FOREIGN KEY ([PaysDestination]) REFERENCES [Pays]([Code])');
    END
    IF OBJECT_ID('LignesCommandes', 'U') IS NOT NULL
    BEGIN
        IF COL_LENGTH('LignesCommandes','UniteStatistique') IS NOT NULL AND OBJECT_ID('FK_LignesCommandes_UniteStatistiques_UniteStatistique', 'F') IS NULL EXEC('ALTER TABLE [LignesCommandes] ADD CONSTRAINT [FK_LignesCommandes_UniteStatistiques_UniteStatistique] FOREIGN KEY ([UniteStatistique]) REFERENCES [UniteStatistiques]([Code])');
        IF COL_LENGTH('LignesCommandes','PaysOrigne') IS NOT NULL AND OBJECT_ID('FK_LignesCommandes_Pays_PaysOrigne', 'F') IS NULL EXEC('ALTER TABLE [LignesCommandes] ADD CONSTRAINT [FK_LignesCommandes_Pays_PaysOrigne] FOREIGN KEY ([PaysOrigne]) REFERENCES [Pays]([Code])');
    END
    IF OBJECT_ID('IncotermsModules', 'U') IS NOT NULL
    BEGIN
        IF OBJECT_ID('FK_IncotermsModules_Incoterms_IncotermId', 'F') IS NULL EXEC('ALTER TABLE [IncotermsModules] ADD CONSTRAINT [FK_IncotermsModules_Incoterms_IncotermId] FOREIGN KEY ([IncotermId]) REFERENCES [Incoterms]([Id]) ON DELETE CASCADE');
        IF OBJECT_ID('FK_IncotermsModules_Modules_ModuleId', 'F') IS NULL EXEC('ALTER TABLE [IncotermsModules] ADD CONSTRAINT [FK_IncotermsModules_Modules_ModuleId] FOREIGN KEY ([ModuleId]) REFERENCES [Modules]([Id]) ON DELETE CASCADE');
    END
    IF OBJECT_ID('BureauxDouanes', 'U') IS NOT NULL AND COL_LENGTH('BureauxDouanes','ModuleId') IS NOT NULL AND OBJECT_ID('FK_BureauxDouanes_Modules_ModuleId', 'F') IS NULL EXEC('ALTER TABLE [BureauxDouanes] ADD CONSTRAINT [FK_BureauxDouanes_Modules_ModuleId] FOREIGN KEY ([ModuleId]) REFERENCES [Modules]([Id])');
    IF OBJECT_ID('Aeroports', 'U') IS NOT NULL AND COL_LENGTH('Aeroports','PaysId') IS NOT NULL AND OBJECT_ID('FK_Aeroports_Pays_PaysId', 'F') IS NULL EXEC('ALTER TABLE [Aeroports] ADD CONSTRAINT [FK_Aeroports_Pays_PaysId] FOREIGN KEY ([PaysId]) REFERENCES [Pays]([Id])');
    IF OBJECT_ID('Ports', 'U') IS NOT NULL AND COL_LENGTH('Ports','PaysId') IS NOT NULL AND OBJECT_ID('FK_Ports_Pays_PaysId', 'F') IS NULL EXEC('ALTER TABLE [Ports] ADD CONSTRAINT [FK_Ports_Pays_PaysId] FOREIGN KEY ([PaysId]) REFERENCES [Pays]([Id])');

    COMMIT TRANSACTION;
    PRINT 'Script ApplyReferentielIdFirstAndAutoId terminé avec succès.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    DECLARE @Msg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(N'Erreur: %s', 16, 1, @Msg);
END CATCH

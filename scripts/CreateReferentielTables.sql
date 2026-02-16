-- =====================================================
-- Créer toutes les tables du référentiel (format actuel)
-- Id = première colonne, PK sur Id, Code = unique, DEFAULT NEWID() sur Id.
-- BureauxDouanes (pas BureauxDedouanements), Incoterms sans ModuleId + table IncotermsModules.
-- À exécuter sur MS_DECLARATION quand les tables référentiel sont absentes.
-- =====================================================

SET NOCOUNT ON;

-- 1. Pays (déjà Id en premier, pas de FK)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Pays')
CREATE TABLE [dbo].[Pays] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(3) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_Pays] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Pays_Code] UNIQUE ([Code])
);

-- 2. Departements (nom de table = Departements)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Departements')
CREATE TABLE [dbo].[Departements] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(10) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_Departements] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Departements_Code] UNIQUE ([Code])
);

-- 3. Modules
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Modules')
CREATE TABLE [dbo].[Modules] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(3) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_Modules] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Modules_Code] UNIQUE ([Code])
);

-- 4. SectionTariffaires (avant ChapitreTariffaires)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SectionTariffaires')
CREATE TABLE [dbo].[SectionTariffaires] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(10) NOT NULL,
    [Description] nvarchar(255) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_SectionTariffaires] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_SectionTariffaires_Code] UNIQUE ([Code])
);

-- 5. ChapitreTariffaires (avec SectionTarifaireId)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ChapitreTariffaires')
CREATE TABLE [dbo].[ChapitreTariffaires] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(10) NOT NULL,
    [Description] nvarchar(255) NOT NULL,
    [SectionTarifaireId] uniqueidentifier NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_ChapitreTariffaires] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_ChapitreTariffaires_Code] UNIQUE ([Code])
);

-- 6. UniteStatistiques
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UniteStatistiques')
CREATE TABLE [dbo].[UniteStatistiques] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(20) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_UniteStatistiques] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_UniteStatistiques_Code] UNIQUE ([Code])
);

-- 7. CategoriesTarifaires (ChapitreId, pas DivisionCode)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CategoriesTarifaires')
CREATE TABLE [dbo].[CategoriesTarifaires] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(10) NOT NULL,
    [Description] nvarchar(255) NOT NULL,
    [ChapitreId] uniqueidentifier NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_CategoriesTarifaires] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_CategoriesTarifaires_Code] UNIQUE ([Code])
);

-- 8. PositionTariffaires (CategorieId, UniteStatistiqueId)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PositionTariffaires')
CREATE TABLE [dbo].[PositionTariffaires] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(10) NOT NULL,
    [Description] nvarchar(255) NOT NULL,
    [CategorieId] uniqueidentifier NULL,
    [UniteStatistiqueId] uniqueidentifier NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_PositionTariffaires] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_PositionTariffaires_Code] UNIQUE ([Code])
);

-- 9. DivisionTariffaires (ChapitreId)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DivisionTariffaires')
CREATE TABLE [dbo].[DivisionTariffaires] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(10) NOT NULL,
    [Description] nvarchar(255) NOT NULL,
    [ChapitreId] uniqueidentifier NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_DivisionTariffaires] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_DivisionTariffaires_Code] UNIQUE ([Code])
);

-- 10. Incoterms (sans ModuleId — liaison via IncotermsModules)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Incoterms')
CREATE TABLE [dbo].[Incoterms] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(10) NOT NULL,
    [Description] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_Incoterms] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Incoterms_Code] UNIQUE ([Code])
);

-- 11. IncotermsModules (après Incoterms et Modules)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'IncotermsModules')
CREATE TABLE [dbo].[IncotermsModules] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [ModuleId] uniqueidentifier NOT NULL,
    [IncotermId] uniqueidentifier NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_IncotermsModules] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_IncotermsModules_Modules_ModuleId] FOREIGN KEY ([ModuleId]) REFERENCES [dbo].[Modules] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_IncotermsModules_Incoterms_IncotermId] FOREIGN KEY ([IncotermId]) REFERENCES [dbo].[Incoterms] ([Id]) ON DELETE CASCADE
);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_IncotermsModules_ModuleId' AND object_id = OBJECT_ID('IncotermsModules'))
    CREATE INDEX [IX_IncotermsModules_ModuleId] ON [dbo].[IncotermsModules] ([ModuleId]);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_IncotermsModules_IncotermId' AND object_id = OBJECT_ID('IncotermsModules'))
    CREATE INDEX [IX_IncotermsModules_IncotermId] ON [dbo].[IncotermsModules] ([IncotermId]);

-- 12. BureauxDouanes (pas BureauxDedouanements), avec ModuleId
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'BureauxDouanes')
CREATE TABLE [dbo].[BureauxDouanes] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(10) NOT NULL,
    [Description] nvarchar(255) NOT NULL,
    [ModuleId] uniqueidentifier NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_BureauxDouanes] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_BureauxDouanes_Code] UNIQUE ([Code])
);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_BureauxDouanes_ModuleId' AND object_id = OBJECT_ID('BureauxDouanes'))
    CREATE INDEX [IX_BureauxDouanes_ModuleId] ON [dbo].[BureauxDouanes] ([ModuleId]);
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_BureauxDouanes_Modules_ModuleId')
    ALTER TABLE [dbo].[BureauxDouanes] ADD CONSTRAINT [FK_BureauxDouanes_Modules_ModuleId] FOREIGN KEY ([ModuleId]) REFERENCES [dbo].[Modules] ([Id]);

-- 13. Devises
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Devises')
CREATE TABLE [dbo].[Devises] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(3) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_Devises] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Devises_Code] UNIQUE ([Code])
);

-- 14. Corridors
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Corridors')
CREATE TABLE [dbo].[Corridors] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(20) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_Corridors] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Corridors_Code] UNIQUE ([Code])
);

-- 15. Routes
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Routes')
CREATE TABLE [dbo].[Routes] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(20) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_Routes] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Routes_Code] UNIQUE ([Code])
);

-- 16. RoutesNationales
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RoutesNationales')
CREATE TABLE [dbo].[RoutesNationales] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(20) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_RoutesNationales] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_RoutesNationales_Code] UNIQUE ([Code])
);

-- 17. Section
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Section')
CREATE TABLE [dbo].[Section] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(20) NOT NULL,
    [Description] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_Section] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Section_Code] UNIQUE ([Code])
);

-- 18. Troncons
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Troncons')
CREATE TABLE [dbo].[Troncons] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(20) NOT NULL,
    [Description] nvarchar(100) NOT NULL,
    [CorridorId] uniqueidentifier NOT NULL,
    [RouteId] uniqueidentifier NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_Troncons] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Troncons_Code] UNIQUE ([Code])
);

-- 19. TypeTransports
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TypeTransports')
CREATE TABLE [dbo].[TypeTransports] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(20) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_TypeTransports] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_TypeTransports_Code] UNIQUE ([Code])
);

-- 20. UniteDeChargements (Actif + colonnes audit, pas Description/Active)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UniteDeChargements')
CREATE TABLE [dbo].[UniteDeChargements] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(20) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_UniteDeChargements] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_UniteDeChargements_Code] UNIQUE ([Code])
);

-- 21. CarnetAdresses
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CarnetAdresses')
CREATE TABLE [dbo].[CarnetAdresses] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Organisation] uniqueidentifier NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [NIU] nvarchar(100) NULL,
    [Adresse] nvarchar(255) NOT NULL,
    [Pays] nvarchar(100) NOT NULL,
    [Coordonnees] nvarchar(255) NOT NULL,
    [RaisonSociale] nvarchar(255) NOT NULL,
    [NoRC] nvarchar(100) NULL,
    [NoCodeActivite] nvarchar(100) NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_CarnetAdresses] PRIMARY KEY ([Id])
);

-- 22. TauxDeChanges
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TauxDeChanges')
CREATE TABLE [dbo].[TauxDeChanges] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [DeviseId] uniqueidentifier NOT NULL,
    [Source] nvarchar(100) NOT NULL,
    [Taux] decimal(20,5) NOT NULL,
    [ValideDe] nvarchar(50) NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_TauxDeChanges] PRIMARY KEY ([Id])
);

-- 23. Aeroports (après Pays)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Aeroports')
CREATE TABLE [dbo].[Aeroports] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(20) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [PaysId] uniqueidentifier NULL,
    [Actif] bit NOT NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_Aeroports] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Aeroports_Code] UNIQUE ([Code]),
    CONSTRAINT [FK_Aeroports_Pays_PaysId] FOREIGN KEY ([PaysId]) REFERENCES [dbo].[Pays] ([Id])
);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Aeroports_PaysId' AND object_id = OBJECT_ID('Aeroports'))
    CREATE INDEX [IX_Aeroports_PaysId] ON [dbo].[Aeroports] ([PaysId]);

-- 24. Ports (après Pays)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Ports')
CREATE TABLE [dbo].[Ports] (
    [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
    [Code] nvarchar(20) NOT NULL,
    [Nom] nvarchar(max) NOT NULL,
    [PaysId] uniqueidentifier NULL,
    [Actif] bit NOT NULL,
    [Type] nvarchar(2) NULL,
    [CreerLe] datetime2(0) NOT NULL,
    [ModifierLe] datetime2(0) NOT NULL,
    [CreerPar] nvarchar(max) NULL,
    [ModifierPar] nvarchar(max) NULL,
    CONSTRAINT [PK_Ports] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Ports_Code] UNIQUE ([Code]),
    CONSTRAINT [FK_Ports_Pays_PaysId] FOREIGN KEY ([PaysId]) REFERENCES [dbo].[Pays] ([Id])
);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Ports_PaysId' AND object_id = OBJECT_ID('Ports'))
    CREATE INDEX [IX_Ports_PaysId] ON [dbo].[Ports] ([PaysId]);

PRINT 'Tables du référentiel créées (Id en premier, PK sur Id, Code unique, DEFAULT NEWID()).';
GO

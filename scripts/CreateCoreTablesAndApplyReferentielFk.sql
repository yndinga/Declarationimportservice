-- =====================================================
-- Rattrapage : créer les tables noyau (Dossier, Commande, etc.)
-- si elles n'existent pas, puis ajouter index/FK référentiel
-- et marquer la migration AddReferentielTablesAndFk comme appliquée.
--
-- À utiliser quand :
-- - Les tables référentiel existent déjà (créées par la migration)
-- - Les tables Dossier, Commande, etc. n'existent pas (ou ont été supprimées)
-- - La migration a échoué à mi-chemin
-- =====================================================

SET NOCOUNT ON;

-- 1) Créer Dossier si absent
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Dossier')
BEGIN
    CREATE TABLE [dbo].[Dossier] (
        [ID] uniqueidentifier NOT NULL,
        [NoDossier] nvarchar(50) NULL,
        [Etat] int NOT NULL,
        [Transitaire] uniqueidentifier NOT NULL,
        [ImportateurNom] nvarchar(max) NULL,
        [ImportateurAdresse] nvarchar(max) NULL,
        [ImportateurPays] nvarchar(3) NULL,
        [ImportateurNIU] nvarchar(max) NULL,
        [ImportateurCoordonnees] nvarchar(max) NULL,
        [ImportateurRaisonSociale] nvarchar(max) NULL,
        [ImportateurNoRC] nvarchar(max) NULL,
        [ImportateurNoCodeActivite] nvarchar(max) NULL,
        [ExportateurNom] nvarchar(max) NULL,
        [ExportateurAdresse] nvarchar(max) NULL,
        [ExportateurPays] nvarchar(3) NULL,
        [ExportateurCoordonnees] nvarchar(max) NULL,
        [ExportateurRaisonSociale] nvarchar(max) NULL,
        [DateDebut] datetime2(0) NULL,
        [DateFin] datetime2(0) NULL,
        [NotifierSMS] nvarchar(max) NULL,
        [Departement] nvarchar(10) NULL,
        [Module] nvarchar(20) NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NOT NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Dossier] PRIMARY KEY ([ID])
    );
    CREATE UNIQUE INDEX [IX_Dossier_NoDossier] ON [dbo].[Dossier] ([NoDossier]) WHERE [NoDossier] IS NOT NULL;
END
GO

-- 2) Créer Commande si absent
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Commande')
BEGIN
    CREATE TABLE [dbo].[Commande] (
        [ID] uniqueidentifier NOT NULL,
        [DossierId] uniqueidentifier NOT NULL,
        [NoFacture] nvarchar(250) NOT NULL,
        [Intitule] nvarchar(250) NOT NULL,
        [Incoterm] nvarchar(10) NULL,
        [Devise] nvarchar(3) NULL,
        [PaysProvenance] nvarchar(3) NULL,
        [PaysDebarquement] nvarchar(3) NULL,
        [PaysDestination] nvarchar(3) NULL,
        [DestinationFinale] nvarchar(250) NOT NULL,
        [RelationsFournisseur] nvarchar(max) NOT NULL,
        [BureauDedouanement] nvarchar(10) NULL,
        [DomicilBanque] nvarchar(max) NOT NULL,
        [DomicilAgence] nvarchar(250) NULL,
        [DomicilNoCompte] nvarchar(250) NOT NULL,
        [FretDevise] decimal(18,5) NULL,
        [FretFCFA] decimal(18,5) NULL,
        [AssuranceDevise] decimal(18,5) NULL,
        [AssuranceFCFA] decimal(18,2) NULL,
        [AutresChargesDevise] decimal(18,5) NULL,
        [AutresChargesFCFA] decimal(18,5) NULL,
        [MasseBrute] decimal(18,5) NULL,
        [MasseNette] decimal(18,5) NULL,
        [ValeurDevise] decimal(18,5) NULL,
        [ValeurFCFA] decimal(18,5) NULL,
        [Volume] decimal(18,5) NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NOT NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Commande] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_Commande_Dossier_DossierId] FOREIGN KEY ([DossierId]) REFERENCES [dbo].[Dossier] ([ID]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_Commande_DossierId] ON [dbo].[Commande] ([DossierId]);
END
GO

-- 3) Créer LignesCommande si absent
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LignesCommande')
BEGIN
    CREATE TABLE [dbo].[LignesCommande] (
        [ID] uniqueidentifier NOT NULL,
        [CommandeId] uniqueidentifier NOT NULL,
        [NoLigne] int NOT NULL,
        [PositionTarifaire] bigint NOT NULL,
        [Désignation] nvarchar(250) NOT NULL,
        [Marque] nvarchar(250) NOT NULL,
        [Colisage] nvarchar(250) NOT NULL,
        [MasseBrute] decimal(18,5) NULL,
        [MasseNette] decimal(18,5) NULL,
        [Volume] decimal(18,5) NULL,
        [Quantite] decimal(18,5) NULL,
        [PrixUnitaire] decimal(18,5) NULL,
        [ValeurDevise] decimal(18,5) NULL,
        [ValeurFCFA] decimal(18,5) NULL,
        [UniteStatistique] nvarchar(20) NULL,
        [PaysOrigne] nvarchar(3) NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NOT NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_LignesCommande] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_LignesCommande_Commande_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [dbo].[Commande] ([ID]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_LignesCommande_CommandeId] ON [dbo].[LignesCommande] ([CommandeId]);
END
GO

-- 4) Créer Aerien, Fluvial, Maritime, Routiers si absents
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Aerien')
BEGIN
    CREATE TABLE [dbo].[Aerien] (
        [ID] uniqueidentifier NOT NULL,
        [CommandeId] uniqueidentifier NOT NULL,
        [AeroportEmbarquement] nvarchar(max) NOT NULL,
        [AeroportDebarquement] nvarchar(max) NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NOT NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Aerien] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_Aerien_Commande_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [dbo].[Commande] ([ID]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_Aerien_CommandeId] ON [dbo].[Aerien] ([CommandeId]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Fluvial')
BEGIN
    CREATE TABLE [dbo].[Fluvial] (
        [ID] uniqueidentifier NOT NULL,
        [CommandeId] uniqueidentifier NOT NULL,
        [FleuveEmbarquement] nvarchar(max) NOT NULL,
        [FleuveDebarquement] nvarchar(max) NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NOT NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Fluvial] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_Fluvial_Commande_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [dbo].[Commande] ([ID]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_Fluvial_CommandeId] ON [dbo].[Fluvial] ([CommandeId]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Maritime')
BEGIN
    CREATE TABLE [dbo].[Maritime] (
        [ID] uniqueidentifier NOT NULL,
        [CommandeId] uniqueidentifier NOT NULL,
        [PortEmbarquement] nvarchar(max) NOT NULL,
        [PortDebarquement] nvarchar(max) NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NOT NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Maritime] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_Maritime_Commande_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [dbo].[Commande] ([ID]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_Maritime_CommandeId] ON [dbo].[Maritime] ([CommandeId]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Routiers')
BEGIN
    CREATE TABLE [dbo].[Routiers] (
        [ID] uniqueidentifier NOT NULL,
        [CommandeId] uniqueidentifier NOT NULL,
        [RouteNationale] nvarchar(max) NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NOT NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Routiers] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_Routiers_Commande_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [dbo].[Commande] ([ID]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_Routiers_CommandeId] ON [dbo].[Routiers] ([CommandeId]);
END
GO

-- 5) Index et FK vers le référentiel (si pas déjà présents)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Dossier_Departement' AND object_id = OBJECT_ID('Dossier'))
    CREATE INDEX [IX_Dossier_Departement] ON [dbo].[Dossier] ([Departement]);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Dossier_ImportateurPays' AND object_id = OBJECT_ID('Dossier'))
    CREATE INDEX [IX_Dossier_ImportateurPays] ON [dbo].[Dossier] ([ImportateurPays]);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Dossier_ExportateurPays' AND object_id = OBJECT_ID('Dossier'))
    CREATE INDEX [IX_Dossier_ExportateurPays] ON [dbo].[Dossier] ([ExportateurPays]);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Dossier_Module' AND object_id = OBJECT_ID('Dossier'))
    CREATE INDEX [IX_Dossier_Module] ON [dbo].[Dossier] ([Module]);

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Dossier_Departments_Departement')
    ALTER TABLE [dbo].[Dossier] ADD CONSTRAINT [FK_Dossier_Departments_Departement] FOREIGN KEY ([Departement]) REFERENCES [dbo].[Departments] ([Code]);
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Dossier_Modules_Module')
    ALTER TABLE [dbo].[Dossier] ADD CONSTRAINT [FK_Dossier_Modules_Module] FOREIGN KEY ([Module]) REFERENCES [dbo].[Modules] ([Code]);
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Dossier_Pays_ImportateurPays')
    ALTER TABLE [dbo].[Dossier] ADD CONSTRAINT [FK_Dossier_Pays_ImportateurPays] FOREIGN KEY ([ImportateurPays]) REFERENCES [dbo].[Pays] ([Code]);
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Dossier_Pays_ExportateurPays')
    ALTER TABLE [dbo].[Dossier] ADD CONSTRAINT [FK_Dossier_Pays_ExportateurPays] FOREIGN KEY ([ExportateurPays]) REFERENCES [dbo].[Pays] ([Code]);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Commande_BureauDedouanement' AND object_id = OBJECT_ID('Commande'))
    CREATE INDEX [IX_Commande_BureauDedouanement] ON [dbo].[Commande] ([BureauDedouanement]);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Commande_Devise' AND object_id = OBJECT_ID('Commande'))
    CREATE INDEX [IX_Commande_Devise] ON [dbo].[Commande] ([Devise]);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Commande_Incoterm' AND object_id = OBJECT_ID('Commande'))
    CREATE INDEX [IX_Commande_Incoterm] ON [dbo].[Commande] ([Incoterm]);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Commande_PaysProvenance' AND object_id = OBJECT_ID('Commande'))
    CREATE INDEX [IX_Commande_PaysProvenance] ON [dbo].[Commande] ([PaysProvenance]);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Commande_PaysDebarquement' AND object_id = OBJECT_ID('Commande'))
    CREATE INDEX [IX_Commande_PaysDebarquement] ON [dbo].[Commande] ([PaysDebarquement]);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Commande_PaysDestination' AND object_id = OBJECT_ID('Commande'))
    CREATE INDEX [IX_Commande_PaysDestination] ON [dbo].[Commande] ([PaysDestination]);

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Commande_BureauxDedouanements_BureauDedouanement')
    ALTER TABLE [dbo].[Commande] ADD CONSTRAINT [FK_Commande_BureauxDedouanements_BureauDedouanement] FOREIGN KEY ([BureauDedouanement]) REFERENCES [dbo].[BureauxDedouanements] ([Code]);
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Commande_Devises_Devise')
    ALTER TABLE [dbo].[Commande] ADD CONSTRAINT [FK_Commande_Devises_Devise] FOREIGN KEY ([Devise]) REFERENCES [dbo].[Devises] ([Code]);
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Commande_Incoterms_Incoterm')
    ALTER TABLE [dbo].[Commande] ADD CONSTRAINT [FK_Commande_Incoterms_Incoterm] FOREIGN KEY ([Incoterm]) REFERENCES [dbo].[Incoterms] ([Code]);
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Commande_Pays_PaysProvenance')
    ALTER TABLE [dbo].[Commande] ADD CONSTRAINT [FK_Commande_Pays_PaysProvenance] FOREIGN KEY ([PaysProvenance]) REFERENCES [dbo].[Pays] ([Code]);
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Commande_Pays_PaysDebarquement')
    ALTER TABLE [dbo].[Commande] ADD CONSTRAINT [FK_Commande_Pays_PaysDebarquement] FOREIGN KEY ([PaysDebarquement]) REFERENCES [dbo].[Pays] ([Code]);
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Commande_Pays_PaysDestination')
    ALTER TABLE [dbo].[Commande] ADD CONSTRAINT [FK_Commande_Pays_PaysDestination] FOREIGN KEY ([PaysDestination]) REFERENCES [dbo].[Pays] ([Code]);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_LignesCommande_UniteStatistique' AND object_id = OBJECT_ID('LignesCommande'))
    CREATE INDEX [IX_LignesCommande_UniteStatistique] ON [dbo].[LignesCommande] ([UniteStatistique]);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_LignesCommande_PaysOrigne' AND object_id = OBJECT_ID('LignesCommande'))
    CREATE INDEX [IX_LignesCommande_PaysOrigne] ON [dbo].[LignesCommande] ([PaysOrigne]);

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_LignesCommande_UniteStatistiques_UniteStatistique')
    ALTER TABLE [dbo].[LignesCommande] ADD CONSTRAINT [FK_LignesCommande_UniteStatistiques_UniteStatistique] FOREIGN KEY ([UniteStatistique]) REFERENCES [dbo].[UniteStatistiques] ([Code]);
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_LignesCommande_Pays_PaysOrigne')
    ALTER TABLE [dbo].[LignesCommande] ADD CONSTRAINT [FK_LignesCommande_Pays_PaysOrigne] FOREIGN KEY ([PaysOrigne]) REFERENCES [dbo].[Pays] ([Code]);

-- 6) Marquer la migration AddReferentielTablesAndFk comme appliquée
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20260131172924_AddReferentielTablesAndFk')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260131172924_AddReferentielTablesAndFk', N'8.0.10');

PRINT 'Rattrapage terminé : tables noyau + FK référentiel + historique migration.';
GO

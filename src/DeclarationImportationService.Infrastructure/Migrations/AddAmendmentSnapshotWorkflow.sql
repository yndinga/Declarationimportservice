IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [CarnetAdresses] (
        [Id] uniqueidentifier NOT NULL,
        [Organisation] nvarchar(50) NOT NULL,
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
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_CarnetAdresses] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Corridors] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Corridors] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Departements] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(10) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Departements] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_Departements_Code] UNIQUE ([Code])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Devises] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(3) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Devises] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_Devises_Code] UNIQUE ([Code])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [DivisionTariffaires] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(10) NOT NULL,
        [Description] nvarchar(255) NOT NULL,
        [ChapitreId] uniqueidentifier NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_DivisionTariffaires] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Etats] (
        [Id] uniqueidentifier NOT NULL,
        [Libelle] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [CodeEcran] nvarchar(450) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Etats] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Incoterms] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(10) NOT NULL,
        [Description] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Incoterms] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_Incoterms_Code] UNIQUE ([Code])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [ModeDeTransports] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(3) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_ModeDeTransports] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_ModeDeTransports_Code] UNIQUE ([Code])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Pays] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(3) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Pays] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_Pays_Code] UNIQUE ([Code])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Routes] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Routes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [RoutesNationales] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_RoutesNationales] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Section] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Description] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Section] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [SectionTariffaires] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(10) NOT NULL,
        [Description] nvarchar(255) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_SectionTariffaires] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [TauxDeChanges] (
        [Id] uniqueidentifier NOT NULL,
        [DeviseId] uniqueidentifier NOT NULL,
        [Source] nvarchar(100) NOT NULL,
        [Taux] decimal(20,5) NOT NULL,
        [ValideDe] nvarchar(50) NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_TauxDeChanges] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Troncons] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Description] nvarchar(100) NOT NULL,
        [CorridorId] uniqueidentifier NOT NULL,
        [RouteId] uniqueidentifier NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Troncons] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [TypeTransports] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_TypeTransports] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [UniteDeChargements] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_UniteDeChargements] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_UniteDeChargements_Code] UNIQUE ([Code])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [UniteStatistiques] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_UniteStatistiques] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_UniteStatistiques_Code] UNIQUE ([Code])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [BureauxDouanes] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(10) NOT NULL,
        [Description] nvarchar(255) NOT NULL,
        [ModuleId] uniqueidentifier NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_BureauxDouanes] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_BureauxDouanes_Code] UNIQUE ([Code]),
        CONSTRAINT [FK_BureauxDouanes_ModeDeTransports_ModuleId] FOREIGN KEY ([ModuleId]) REFERENCES [ModeDeTransports] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [IncotermsModeDeTransports] (
        [Id] uniqueidentifier NOT NULL,
        [ModeDeTransportId] uniqueidentifier NOT NULL,
        [IncotermId] uniqueidentifier NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_IncotermsModeDeTransports] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_IncotermsModeDeTransports_Incoterms_IncotermId] FOREIGN KEY ([IncotermId]) REFERENCES [Incoterms] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_IncotermsModeDeTransports_ModeDeTransports_ModeDeTransportId] FOREIGN KEY ([ModeDeTransportId]) REFERENCES [ModeDeTransports] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Aeroports] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [Nom] nvarchar(100) NOT NULL,
        [PaysId] uniqueidentifier NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Aeroports] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Aeroports_Pays_PaysId] FOREIGN KEY ([PaysId]) REFERENCES [Pays] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Dossiers] (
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
        [OCRE] nvarchar(16) NOT NULL DEFAULT N'',
        [PCRE] nvarchar(max) NULL,
        [Regime] nvarchar(10) NOT NULL,
        [Departement] nvarchar(10) NULL,
        [ModeDeTransport] nvarchar(3) NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Dossiers] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_Dossiers_Departements_Departement] FOREIGN KEY ([Departement]) REFERENCES [Departements] ([Code]),
        CONSTRAINT [FK_Dossiers_ModeDeTransports_ModeDeTransport] FOREIGN KEY ([ModeDeTransport]) REFERENCES [ModeDeTransports] ([Code]),
        CONSTRAINT [FK_Dossiers_Pays_ExportateurPays] FOREIGN KEY ([ExportateurPays]) REFERENCES [Pays] ([Code]),
        CONSTRAINT [FK_Dossiers_Pays_ImportateurPays] FOREIGN KEY ([ImportateurPays]) REFERENCES [Pays] ([Code])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Ports] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(10) NOT NULL,
        [Nom] nvarchar(255) NOT NULL,
        [PaysId] uniqueidentifier NULL,
        [Actif] bit NOT NULL,
        [Type] nvarchar(2) NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Ports] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Ports_Pays_PaysId] FOREIGN KEY ([PaysId]) REFERENCES [Pays] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [ChapitreTariffaires] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(10) NOT NULL,
        [Description] nvarchar(255) NOT NULL,
        [SectionTarifaireId] uniqueidentifier NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_ChapitreTariffaires] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ChapitreTariffaires_SectionTariffaires_SectionTarifaireId] FOREIGN KEY ([SectionTarifaireId]) REFERENCES [SectionTariffaires] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Commandes] (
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
        [BureauDouane] nvarchar(10) NULL,
        [UniteDeChargement] nvarchar(20) NULL,
        [DomicilBanque] nvarchar(max) NOT NULL,
        [DomicilAgence] nvarchar(250) NULL,
        [DomicilNoCompte] nvarchar(250) NOT NULL,
        [FretDevise] decimal(18,5) NULL,
        [FretFCFA] decimal(18,5) NULL,
        [AssuranceDevise] decimal(18,5) NULL,
        [AssuranceFCFA] decimal(18,5) NULL,
        [AutresChargesDevise] decimal(18,5) NULL,
        [AutresChargesFCFA] decimal(18,5) NULL,
        [MasseBrute] decimal(18,5) NULL,
        [MasseNette] decimal(18,5) NULL,
        [ValeurDevise] decimal(18,5) NULL,
        [ValeurFCFA] decimal(18,5) NULL,
        [Volume] decimal(18,5) NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Commandes] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_Commandes_BureauxDouanes_BureauDouane] FOREIGN KEY ([BureauDouane]) REFERENCES [BureauxDouanes] ([Code]),
        CONSTRAINT [FK_Commandes_Devises_Devise] FOREIGN KEY ([Devise]) REFERENCES [Devises] ([Code]),
        CONSTRAINT [FK_Commandes_Dossiers_DossierId] FOREIGN KEY ([DossierId]) REFERENCES [Dossiers] ([ID]) ON DELETE CASCADE,
        CONSTRAINT [FK_Commandes_Incoterms_Incoterm] FOREIGN KEY ([Incoterm]) REFERENCES [Incoterms] ([Code]),
        CONSTRAINT [FK_Commandes_Pays_PaysDebarquement] FOREIGN KEY ([PaysDebarquement]) REFERENCES [Pays] ([Code]),
        CONSTRAINT [FK_Commandes_Pays_PaysDestination] FOREIGN KEY ([PaysDestination]) REFERENCES [Pays] ([Code]),
        CONSTRAINT [FK_Commandes_Pays_PaysProvenance] FOREIGN KEY ([PaysProvenance]) REFERENCES [Pays] ([Code]),
        CONSTRAINT [FK_Commandes_UniteDeChargements_UniteDeChargement] FOREIGN KEY ([UniteDeChargement]) REFERENCES [UniteDeChargements] ([Code])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [VisaDossiers] (
        [ID] uniqueidentifier NOT NULL,
        [DossierId] uniqueidentifier NOT NULL,
        [Partenaire] nvarchar(250) NULL,
        [Organisation] nvarchar(250) NULL,
        [VisaOK] bit NOT NULL,
        [Message] nvarchar(max) NULL,
        [Licence] nvarchar(500) NULL,
        [Timestamp] datetime2(0) NOT NULL,
        [VisaContenue] nvarchar(max) NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_VisaDossiers] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_VisaDossiers_Dossiers_DossierId] FOREIGN KEY ([DossierId]) REFERENCES [Dossiers] ([ID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [CategoriesTarifaires] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(10) NOT NULL,
        [Description] nvarchar(255) NOT NULL,
        [ChapitreId] uniqueidentifier NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_CategoriesTarifaires] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CategoriesTarifaires_ChapitreTariffaires_ChapitreId] FOREIGN KEY ([ChapitreId]) REFERENCES [ChapitreTariffaires] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Aeriens] (
        [ID] uniqueidentifier NOT NULL,
        [CommandeId] uniqueidentifier NOT NULL,
        [AeroportEmbarquement] nvarchar(max) NOT NULL,
        [AeroportDebarquement] nvarchar(max) NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Aeriens] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_Aeriens_Commandes_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [Commandes] ([ID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Documents] (
        [Id] uniqueidentifier NOT NULL,
        [DossierId] uniqueidentifier NOT NULL,
        [CommandeId] uniqueidentifier NULL,
        [Description] nvarchar(255) NOT NULL,
        [ObjectKey] nvarchar(500) NOT NULL,
        [ContentType] nvarchar(100) NULL,
        [FileSize] bigint NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Documents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Documents_Commandes_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [Commandes] ([ID]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documents_Dossiers_DossierId] FOREIGN KEY ([DossierId]) REFERENCES [Dossiers] ([ID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Fluvials] (
        [ID] uniqueidentifier NOT NULL,
        [CommandeId] uniqueidentifier NOT NULL,
        [FleuveEmbarquement] nvarchar(max) NOT NULL,
        [FleuveDebarquement] nvarchar(max) NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Fluvials] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_Fluvials_Commandes_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [Commandes] ([ID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [LignesCommandes] (
        [ID] uniqueidentifier NOT NULL,
        [CommandeId] uniqueidentifier NOT NULL,
        [NoLigne] int NOT NULL,
        [PositionTarifaire] nvarchar(11) NOT NULL,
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
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_LignesCommandes] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_LignesCommandes_Commandes_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [Commandes] ([ID]) ON DELETE CASCADE,
        CONSTRAINT [FK_LignesCommandes_Pays_PaysOrigne] FOREIGN KEY ([PaysOrigne]) REFERENCES [Pays] ([Code]),
        CONSTRAINT [FK_LignesCommandes_UniteStatistiques_UniteStatistique] FOREIGN KEY ([UniteStatistique]) REFERENCES [UniteStatistiques] ([Code])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Maritimes] (
        [ID] uniqueidentifier NOT NULL,
        [CommandeId] uniqueidentifier NOT NULL,
        [PortEmbarquement] nvarchar(max) NOT NULL,
        [PortDebarquement] nvarchar(max) NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Maritimes] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_Maritimes_Commandes_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [Commandes] ([ID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [Routiers] (
        [ID] uniqueidentifier NOT NULL,
        [CommandeId] uniqueidentifier NOT NULL,
        [RouteNationale] nvarchar(max) NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Routiers] PRIMARY KEY ([ID]),
        CONSTRAINT [FK_Routiers_Commandes_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [Commandes] ([ID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE TABLE [PositionTariffaires] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(11) NOT NULL,
        [Description] nvarchar(255) NOT NULL,
        [CategorieId] uniqueidentifier NULL,
        [UniteStatistiqueId] uniqueidentifier NULL,
        [Actif] bit NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_PositionTariffaires] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PositionTariffaires_CategoriesTarifaires_CategorieId] FOREIGN KEY ([CategorieId]) REFERENCES [CategoriesTarifaires] ([Id]),
        CONSTRAINT [FK_PositionTariffaires_UniteStatistiques_UniteStatistiqueId] FOREIGN KEY ([UniteStatistiqueId]) REFERENCES [UniteStatistiques] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Code', N'CreerLe', N'CreerPar', N'ModifierLe', N'ModifierPar', N'Nom') AND [object_id] = OBJECT_ID(N'[Departements]'))
        SET IDENTITY_INSERT [Departements] ON;
    EXEC(N'INSERT INTO [Departements] ([Id], [Actif], [Code], [CreerLe], [CreerPar], [ModifierLe], [ModifierPar], [Nom])
    VALUES (''2e29ede3-98da-45d2-89ce-fb0a9754b368'', CAST(1 AS bit), N''PLA'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Plateaux''),
    (''3062ec69-2049-4af8-9e9a-078aca8adc0a'', CAST(1 AS bit), N''DJL'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''DJOUE-LEFINI''),
    (''3f987782-2d8e-473a-b192-8c0d74169ce7'', CAST(1 AS bit), N''KOU'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Kouilou''),
    (''4d7cc6ee-12b2-4c6b-a0ff-7ef2c935cd69'', CAST(1 AS bit), N''LEK'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Lékoumou''),
    (''6c4076a5-88b9-4d62-8a4c-6c7799c7851f'', CAST(1 AS bit), N''NKA'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''NKENI-ALIMA''),
    (''72b41fc4-b5ac-4d35-b192-b05be41b98a2'', CAST(1 AS bit), N''CUV'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Cuvette''),
    (''748de4bf-2eb2-4de4-96e9-b30708c1435f'', CAST(1 AS bit), N''PNR'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Pointe-Noire''),
    (''93dafd21-293d-4ad4-9587-95253696f9d8'', CAST(1 AS bit), N''CGO'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''CONGO-OUBANGUI''),
    (''a1994431-e256-4694-a5a6-e51e07abbeab'', CAST(1 AS bit), N''LIK'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Likouala''),
    (''bc5fe015-b1e3-4f56-a2c5-a9b859b75c4f'', CAST(1 AS bit), N''BZV'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Brazzaville''),
    (''c64d2f9e-89a3-4c68-8201-c3d081aa98b1'', CAST(1 AS bit), N''POO'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Pool''),
    (''cdc5f6a8-cd85-4ff2-a304-8649250c7004'', CAST(1 AS bit), N''NIA'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Niari''),
    (''d13ade94-bff6-4b49-b15d-6c15fc3f67a6'', CAST(1 AS bit), N''BOU'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Bouenza''),
    (''f80e1215-400a-4f23-89b7-495e073bb9ba'', CAST(1 AS bit), N''SAN'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Sangha''),
    (''faadf3b6-c26e-41b6-bcb6-1ef5347d65b6'', CAST(1 AS bit), N''CUO'', ''2025-01-01T00:00:00Z'', N''System'', ''2025-01-01T00:00:00Z'', N''System'', N''Cuvette-Ouest'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Code', N'CreerLe', N'CreerPar', N'ModifierLe', N'ModifierPar', N'Nom') AND [object_id] = OBJECT_ID(N'[Departements]'))
        SET IDENTITY_INSERT [Departements] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Aeriens_CommandeId] ON [Aeriens] ([CommandeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Aeroports_Code] ON [Aeroports] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Aeroports_PaysId] ON [Aeroports] ([PaysId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BureauxDouanes_Code] ON [BureauxDouanes] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BureauxDouanes_ModuleId] ON [BureauxDouanes] ([ModuleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CategoriesTarifaires_ChapitreId] ON [CategoriesTarifaires] ([ChapitreId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CategoriesTarifaires_Code] ON [CategoriesTarifaires] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ChapitreTariffaires_Code] ON [ChapitreTariffaires] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ChapitreTariffaires_SectionTarifaireId] ON [ChapitreTariffaires] ([SectionTarifaireId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Commandes_BureauDouane] ON [Commandes] ([BureauDouane]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Commandes_Devise] ON [Commandes] ([Devise]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Commandes_DossierId] ON [Commandes] ([DossierId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Commandes_Incoterm] ON [Commandes] ([Incoterm]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Commandes_PaysDebarquement] ON [Commandes] ([PaysDebarquement]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Commandes_PaysDestination] ON [Commandes] ([PaysDestination]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Commandes_PaysProvenance] ON [Commandes] ([PaysProvenance]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Commandes_UniteDeChargement] ON [Commandes] ([UniteDeChargement]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Corridors_Code] ON [Corridors] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Departements_Code] ON [Departements] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Devises_Code] ON [Devises] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DivisionTariffaires_Code] ON [DivisionTariffaires] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Documents_CommandeId] ON [Documents] ([CommandeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Documents_DossierId] ON [Documents] ([DossierId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Dossiers_Departement] ON [Dossiers] ([Departement]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Dossiers_ExportateurPays] ON [Dossiers] ([ExportateurPays]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Dossiers_ImportateurPays] ON [Dossiers] ([ImportateurPays]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Dossiers_ModeDeTransport] ON [Dossiers] ([ModeDeTransport]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Dossiers_NoDossier] ON [Dossiers] ([NoDossier]) WHERE [NoDossier] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Etats_CodeEcran] ON [Etats] ([CodeEcran]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Fluvials_CommandeId] ON [Fluvials] ([CommandeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Incoterms_Code] ON [Incoterms] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IncotermsModeDeTransports_IncotermId] ON [IncotermsModeDeTransports] ([IncotermId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IncotermsModeDeTransports_ModeDeTransportId] ON [IncotermsModeDeTransports] ([ModeDeTransportId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LignesCommandes_CommandeId] ON [LignesCommandes] ([CommandeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LignesCommandes_PaysOrigne] ON [LignesCommandes] ([PaysOrigne]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LignesCommandes_UniteStatistique] ON [LignesCommandes] ([UniteStatistique]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Maritimes_CommandeId] ON [Maritimes] ([CommandeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ModeDeTransports_Code] ON [ModeDeTransports] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Pays_Code] ON [Pays] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Ports_Code] ON [Ports] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Ports_PaysId] ON [Ports] ([PaysId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PositionTariffaires_CategorieId] ON [PositionTariffaires] ([CategorieId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PositionTariffaires_Code] ON [PositionTariffaires] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PositionTariffaires_UniteStatistiqueId] ON [PositionTariffaires] ([UniteStatistiqueId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Routes_Code] ON [Routes] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RoutesNationales_Code] ON [RoutesNationales] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Routiers_CommandeId] ON [Routiers] ([CommandeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Section_Code] ON [Section] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SectionTariffaires_Code] ON [SectionTariffaires] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Troncons_Code] ON [Troncons] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TypeTransports_Code] ON [TypeTransports] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UniteDeChargements_Code] ON [UniteDeChargements] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UniteStatistiques_Code] ON [UniteStatistiques] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_VisaDossiers_DossierId] ON [VisaDossiers] ([DossierId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624121141_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260624121141_InitialCreate', N'10.0.8');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626120000_RenameBureauDouanesModuleIdToModeDeTransportId'
)
BEGIN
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
            UPDATE [dbo].[BureauxDouanes]
            SET [ModeDeTransportId] = COALESCE([ModeDeTransportId], [ModuleId]);
            ALTER TABLE [dbo].[BureauxDouanes] DROP COLUMN [ModuleId];
        END

        IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'ModeDeTransportId')
            ALTER TABLE [dbo].[BureauxDouanes] ADD [ModeDeTransportId] uniqueidentifier NULL;

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BureauxDouanes') AND name = N'IX_BureauxDouanes_ModeDeTransportId')
            CREATE INDEX [IX_BureauxDouanes_ModeDeTransportId] ON [dbo].[BureauxDouanes] ([ModeDeTransportId]);

        IF OBJECT_ID(N'dbo.ModeDeTransports', N'U') IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_BureauxDouanes_ModeDeTransports_ModeDeTransportId')
            ALTER TABLE [dbo].[BureauxDouanes]
            ADD CONSTRAINT [FK_BureauxDouanes_ModeDeTransports_ModeDeTransportId]
            FOREIGN KEY ([ModeDeTransportId]) REFERENCES [dbo].[ModeDeTransports] ([Id]) ON DELETE SET NULL;
    END
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626120000_RenameBureauDouanesModuleIdToModeDeTransportId'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260626120000_RenameBureauDouanesModuleIdToModeDeTransportId', N'10.0.8');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626123000_DropBureauDouanesModeDeTransport'
)
BEGIN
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
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626123000_DropBureauDouanesModeDeTransport'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260626123000_DropBureauDouanesModeDeTransport', N'10.0.8');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260627103000_AddRelationsFournisseurReferentiel'
)
BEGIN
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
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260627103000_AddRelationsFournisseurReferentiel'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260627103000_AddRelationsFournisseurReferentiel', N'10.0.8');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628160000_AddCommandeMotifTransactionModalitesPaiement'
)
BEGIN
    IF COL_LENGTH(N'dbo.Commandes', N'MotifTransaction') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Commandes]
            ADD [MotifTransaction] nvarchar(250) NOT NULL
                CONSTRAINT [DF_Commandes_MotifTransaction] DEFAULT N'';
    END;

    IF COL_LENGTH(N'dbo.Commandes', N'ModalitesPaiement') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Commandes]
            ADD [ModalitesPaiement] nvarchar(250) NULL;
    END;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628160000_AddCommandeMotifTransactionModalitesPaiement'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260628160000_AddCommandeMotifTransactionModalitesPaiement', N'10.0.8');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260630203000_AddModalitesPaiementsReferentiel'
)
BEGIN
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
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260630203000_AddModalitesPaiementsReferentiel'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260630203000_AddModalitesPaiementsReferentiel', N'10.0.8');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260714120000_AddRegimeToPositionTarifaire'
)
BEGIN
    IF COL_LENGTH(N'dbo.PositionTarifaires', N'Regime') IS NULL
    BEGIN
        ALTER TABLE [dbo].[PositionTarifaires]
            ADD [Regime] nvarchar(10) NOT NULL
                CONSTRAINT [DF_PositionTarifaires_Regime] DEFAULT N'DI';
    END;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260714120000_AddRegimeToPositionTarifaire'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260714120000_AddRegimeToPositionTarifaire', N'10.0.8');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN

    IF NOT EXISTS (SELECT 1 FROM [Etats] WHERE [Code] = 57)
    BEGIN
        INSERT INTO [Etats] ([Id], [Code], [Libelle], [Description], [CodeEcran], [UsageUI], [Actif], [CreerLe], [ModifierLe], [CreerPar], [ModifierPar])
        VALUES ('F4E6C12F-8792-4F73-9E23-7F3C4DAB5757', 57, N'En cours d''amendement', N'Declaration ouverte avec amendement actif', N'ECA', N'Declaration bloquee pendant un amendement', 1, SYSUTCDATETIME(), NULL, N'System', NULL)
    END
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN
    CREATE TABLE [Amendements] (
        [Id] uniqueidentifier NOT NULL,
        [DossierId] uniqueidentifier NOT NULL,
        [NumeroAmendement] nvarchar(50) NULL,
        [TypeAmendement] nvarchar(50) NOT NULL,
        [Etat] int NOT NULL,
        [Motif] nvarchar(1000) NULL,
        [Observation] nvarchar(2000) NULL,
        [DateDemande] datetime2(0) NOT NULL,
        [DateValidation] datetime2(0) NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_Amendements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Amendements_Dossiers_DossierId] FOREIGN KEY ([DossierId]) REFERENCES [Dossiers] ([ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN
    CREATE TABLE [AncienDossiers] (
        [Id] uniqueidentifier NOT NULL,
        [AmendementId] uniqueidentifier NOT NULL,
        [DossierId] uniqueidentifier NOT NULL,
        [NoDossier] nvarchar(50) NULL,
        [SnapshotVersion] int NOT NULL,
        [SnapshotJson] nvarchar(max) NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_AncienDossiers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AncienDossiers_Amendements_AmendementId] FOREIGN KEY ([AmendementId]) REFERENCES [Amendements] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AncienDossiers_Dossiers_DossierId] FOREIGN KEY ([DossierId]) REFERENCES [Dossiers] ([ID]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN
    CREATE TABLE [HistoriqueAmendements] (
        [Id] uniqueidentifier NOT NULL,
        [AmendementId] uniqueidentifier NOT NULL,
        [Action] nvarchar(100) NOT NULL,
        [Champ] nvarchar(250) NULL,
        [AncienneValeur] nvarchar(max) NULL,
        [NouvelleValeur] nvarchar(max) NULL,
        [Auteur] nvarchar(250) NULL,
        [DateAction] datetime2(0) NOT NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_HistoriqueAmendements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HistoriqueAmendements_Amendements_AmendementId] FOREIGN KEY ([AmendementId]) REFERENCES [Amendements] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN
    CREATE TABLE [VisaAmendements] (
        [Id] uniqueidentifier NOT NULL,
        [AmendementId] uniqueidentifier NOT NULL,
        [Partenaire] nvarchar(250) NULL,
        [Organisation] nvarchar(250) NULL,
        [VisaOK] bit NOT NULL,
        [Message] nvarchar(max) NULL,
        [Licence] nvarchar(500) NULL,
        [Timestamp] datetime2(0) NOT NULL,
        [VisaContenue] nvarchar(max) NULL,
        [CreerLe] datetime2(0) NOT NULL,
        [ModifierLe] datetime2(0) NULL,
        [CreerPar] nvarchar(max) NULL,
        [ModifierPar] nvarchar(max) NULL,
        CONSTRAINT [PK_VisaAmendements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_VisaAmendements_Amendements_AmendementId] FOREIGN KEY ([AmendementId]) REFERENCES [Amendements] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN
    CREATE INDEX [IX_Amendements_DossierId] ON [Amendements] ([DossierId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Amendements_NumeroAmendement] ON [Amendements] ([NumeroAmendement]) WHERE [NumeroAmendement] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AncienDossiers_AmendementId] ON [AncienDossiers] ([AmendementId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN
    CREATE INDEX [IX_AncienDossiers_DossierId] ON [AncienDossiers] ([DossierId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN
    CREATE INDEX [IX_HistoriqueAmendements_AmendementId] ON [HistoriqueAmendements] ([AmendementId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN
    CREATE INDEX [IX_VisaAmendements_AmendementId] ON [VisaAmendements] ([AmendementId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260808154135_AddAmendmentSnapshotWorkflow'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260808154135_AddAmendmentSnapshotWorkflow', N'10.0.8');
END;

COMMIT;
GO


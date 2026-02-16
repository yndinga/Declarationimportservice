-- =====================================================
-- Migration Référentiel – Création des tables
-- SQL Server – DeclarationImportationService
-- À exécuter après création des models (Domain)
-- =====================================================

-- Pays
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Pays')
BEGIN
    CREATE TABLE Pays (
        Id UNIQUEIDENTIFIER NOT NULL,
        Code NVARCHAR(3) NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_Pays PRIMARY KEY (Id),
        CONSTRAINT UQ_Pays_Code UNIQUE (Code)
    );
END;
GO

-- Départements
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Departments')
BEGIN
    CREATE TABLE Departments (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(10) NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_Departments PRIMARY KEY (Code)
    );
END;
GO

-- Corridors
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Corridors')
BEGIN
    CREATE TABLE Corridors (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(20) NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_Corridors PRIMARY KEY (Code)
    );
END;
GO

-- Routes nationales
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RoutesNationales')
BEGIN
    CREATE TABLE RoutesNationales (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(20) NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_RoutesNationales PRIMARY KEY (Code)
    );
END;
GO

-- Routes
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Routes')
BEGIN
    CREATE TABLE Routes (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(20) NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_Routes PRIMARY KEY (Code)
    );
END;
GO

-- Tronçons (FK: Corridors, Routes)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Troncons')
BEGIN
    CREATE TABLE Troncons (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(20) NOT NULL,
        Description NVARCHAR(100) NOT NULL,
        CorridorId UNIQUEIDENTIFIER NOT NULL,
        RouteId UNIQUEIDENTIFIER NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_Troncons PRIMARY KEY (Code),
        CONSTRAINT FK_Troncons_Corridors FOREIGN KEY (CorridorId) REFERENCES Corridors(Id),
        CONSTRAINT FK_Troncons_Routes FOREIGN KEY (RouteId) REFERENCES Routes(Id)
    );
END;
GO

-- Sections
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Section')
BEGIN
    CREATE TABLE Section (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(20) NOT NULL,
        Description NVARCHAR(100) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_Section PRIMARY KEY (Code)
    );
END;
GO

-- Carnet d'adresses
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CarnetAdresses')
BEGIN
    CREATE TABLE CarnetAdresses (
        Id UNIQUEIDENTIFIER NULL,
        Organisation UNIQUEIDENTIFIER NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        NIU NVARCHAR(100) NULL,
        Adresse NVARCHAR(255) NOT NULL,
        Pays NVARCHAR(100) NOT NULL,
        Coordonnees NVARCHAR(255) NOT NULL,
        RaisonSociale NVARCHAR(255) NOT NULL,
        NoRC NVARCHAR(100) NULL,
        NoCodeActivite NVARCHAR(100) NULL,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_CarnetAdresses PRIMARY KEY (Id)
    );
END;
GO

-- =====================================================
-- TRANSPORT-REFERENTIEL
-- =====================================================

-- Ports (FK: Pays)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Ports')
BEGIN
    CREATE TABLE Ports (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(20) NOT NULL,
        Nom NVARCHAR(MAX) NOT NULL,
        PaysId UNIQUEIDENTIFIER NULL,
        Actif BIT NOT NULL DEFAULT 1,
        Type CHAR(2) NULL,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_Ports PRIMARY KEY (Code),
        CONSTRAINT FK_Ports_Pays FOREIGN KEY (PaysId) REFERENCES Pays(Id),
        CONSTRAINT CK_Ports_Type CHECK (Type IN ('MA','FL'))
    );
END;
GO

-- Aéroports (FK: Pays)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Aeroports')
BEGIN
    CREATE TABLE Aeroports (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(20) NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        PaysId UNIQUEIDENTIFIER NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_Aeroports PRIMARY KEY (Code),
        CONSTRAINT FK_Aeroports_Pays FOREIGN KEY (PaysId) REFERENCES Pays(Id)
    );
END;
GO

-- Modes de transport (table Modules)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Modules')
BEGIN
    CREATE TABLE Modules (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(20) NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_Modules PRIMARY KEY (Code)
    );
END;
GO

-- Types de transport
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TypeTransports')
BEGIN
    CREATE TABLE TypeTransports (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(20) NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_TypeTransports PRIMARY KEY (Code)
    );
END;
GO

-- Unités de chargement (structure spécifique)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UniteDeChargements')
BEGIN
    CREATE TABLE UniteDeChargements (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(20) NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        Description NVARCHAR(MAX) NULL,
        Active BIT NOT NULL DEFAULT 1,
        Revision BIGINT NOT NULL,
        SyncedAt DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        CONSTRAINT PK_UniteDeChargements PRIMARY KEY (Code)
    );
END;
GO

-- Unités statistiques
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UniteStatistiques')
BEGIN
    CREATE TABLE UniteStatistiques (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(20) NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_UniteStatistiques PRIMARY KEY (Code)
    );
END;
GO

-- =====================================================
-- DOUANE-REFERENTIEL
-- =====================================================

-- Sections tarifaires
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SectionTariffaires')
BEGIN
    CREATE TABLE SectionTariffaires (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(10) NOT NULL,
        Description NVARCHAR(255) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_SectionTariffaires PRIMARY KEY (Code)
    );
END;
GO

-- Chapitres tarifaires
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ChapitreTariffaires')
BEGIN
    CREATE TABLE ChapitreTariffaires (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(10) NOT NULL,
        Description NVARCHAR(255) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_ChapitreTariffaires PRIMARY KEY (Code)
    );
END;
GO

-- Divisions tarifaires (FK: ChapitreTariffaires)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DivisionTariffaires')
BEGIN
    CREATE TABLE DivisionTariffaires (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(10) NOT NULL,
        Description NVARCHAR(255) NOT NULL,
        ChapitreId UNIQUEIDENTIFIER NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_DivisionTariffaires PRIMARY KEY (Code),
        CONSTRAINT FK_DivisionTariffaires_Chapitre FOREIGN KEY (ChapitreId) REFERENCES ChapitreTariffaires(Id)
    );
END;
GO

-- Catégories tarifaires
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CategoriesTarifaires')
BEGIN
    CREATE TABLE CategoriesTarifaires (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(10) NOT NULL,
        Description NVARCHAR(255) NOT NULL,
        DivisionCode NVARCHAR(10) NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_CategoriesTarifaires PRIMARY KEY (Code)
    );
END;
GO

-- Positions tarifaires (FK: CategoriesTarifaires)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PositionTariffaires')
BEGIN
    CREATE TABLE PositionTariffaires (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(10) NOT NULL,
        Description NVARCHAR(255) NOT NULL,
        CategorieCodeId UNIQUEIDENTIFIER NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_PositionTariffaires PRIMARY KEY (Code),
        CONSTRAINT FK_PositionTariffaires_Categorie FOREIGN KEY (CategorieCodeId) REFERENCES CategoriesTarifaires(Id)
    );
END;
GO

-- Incoterms (FK: Modules)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Incoterms')
BEGIN
    CREATE TABLE Incoterms (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(10) NOT NULL,
        Description NVARCHAR(100) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        ModuleId UNIQUEIDENTIFIER NOT NULL,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_Incoterms PRIMARY KEY (Code),
        CONSTRAINT FK_Incoterms_Module FOREIGN KEY (ModuleId) REFERENCES Modules(Id)
    );
END;
GO

-- Bureaux de douane
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'BureauxDedouanements')
BEGIN
    CREATE TABLE BureauxDedouanements (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(10) NOT NULL,
        Description NVARCHAR(255) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_BureauxDedouanements PRIMARY KEY (Code)
    );
END;
GO

-- =====================================================
-- FINANCE-REFERENTIEL
-- =====================================================

-- Devises
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Devises')
BEGIN
    CREATE TABLE Devises (
        Id UNIQUEIDENTIFIER NULL,
        Code NVARCHAR(3) NOT NULL,
        Nom NVARCHAR(100) NOT NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_Devises PRIMARY KEY (Code)
    );
END;
GO

-- Taux de change (FK: Devises)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TauxDeChanges')
BEGIN
    CREATE TABLE TauxDeChanges (
        Id UNIQUEIDENTIFIER NULL,
        DeviseId UNIQUEIDENTIFIER NOT NULL,
        Source NVARCHAR(100) NOT NULL,
        Taux DECIMAL(20, 5) NOT NULL,
        ValideDe NVARCHAR(50) NULL,
        Actif BIT NOT NULL DEFAULT 1,
        CreerLe DATETIMEOFFSET NULL,
        CreerPar NVARCHAR(100) NULL,
        ModifierLe DATETIMEOFFSET NULL,
        ModifierPar NVARCHAR(100) NULL,
        CONSTRAINT PK_TauxDeChanges PRIMARY KEY (Id),
        CONSTRAINT FK_TauxDeChanges_Devise FOREIGN KEY (DeviseId) REFERENCES Devises(Id)
    );
END;
GO

-- Fin migration Référentiel

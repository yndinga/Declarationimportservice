namespace DeclarationImportationService.Infrastructure;

using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;

public class DatabaseMigrator : IDatabaseMigrator
{
    private readonly DossierDbContext _context;

    public DatabaseMigrator(DossierDbContext context)
    {
        _context = context;
    }

    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            Console.WriteLine("DÃ©but de la migration de la base de donnÃ©es...");
            
            // VÃ©rifier si la base de donnÃ©es existe
            Console.WriteLine("VÃ©rification de l'existence de la base de donnÃ©es...");
            var dbExists = await _context.Database.CanConnectAsync(cancellationToken);
            Console.WriteLine($"Base de donnÃ©es existante : {dbExists}");

            // Les environnements de developpement peuvent avoir un historique EF desynchronise.
            // On garantit d'abord les tables utilisees par l'application avant la migration complete.
            await EnsureDossierCompatibilityColumnsAsync(cancellationToken);
            await EnsureCommandeCompatibilityColumnsAsync(cancellationToken);
            await EnsureDocumentCompatibilityAsync(cancellationToken);
            await EnsureCarnetAdresseCompatibilityAsync(cancellationToken);
            await EnsureAmendmentCompatibilityAsync(cancellationToken);
            // Obtenir les migrations en attente
            var pendingMigrations = await _context.Database.GetPendingMigrationsAsync(cancellationToken);
            Console.WriteLine($"Migrations en attente : {string.Join(", ", pendingMigrations)}");

            // Appliquer les migrations
            Console.WriteLine("Application des migrations...");
            await _context.Database.MigrateAsync(cancellationToken);
            await EnsureDossierCompatibilityColumnsAsync(cancellationToken);
            await EnsureCommandeCompatibilityColumnsAsync(cancellationToken);
            await EnsureDocumentCompatibilityAsync(cancellationToken);
            await EnsureCarnetAdresseCompatibilityAsync(cancellationToken);
            await EnsureAmendmentCompatibilityAsync(cancellationToken);
            Console.WriteLine("Migrations appliquÃ©es avec succÃ¨s");

            // VÃ©rifier les tables
            var tables = await _context.Database
                .SqlQueryRaw<string>("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'")
                .ToListAsync(cancellationToken);
            Console.WriteLine($"Tables existantes : {string.Join(", ", tables)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la migration : {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"DÃ©tails de l'erreur : {ex.InnerException.Message}");
            }
            // Message explicite si le fichier .mdf existe dÃ©jÃ  (base dÃ©tachÃ©e ou fichiers orphelins)
            var fullMessage = ex.InnerException?.Message ?? ex.Message;
            if (fullMessage.Contains("already exists", StringComparison.OrdinalIgnoreCase) && fullMessage.Contains(".mdf", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(">>> Conseil : La base MS_DECLARATION n'existe plus dans SQL Server mais les fichiers .mdf/.ldf sont encore sur le disque. Soit attacher la base (ATTACH), soit supprimer les fichiers orphelins dans le dossier data SQL Server, puis redÃ©marrer l'application.");
            }
            throw;
        }
    }

    private async Task EnsureDossierCompatibilityColumnsAsync(CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('dbo.Dossiers', 'OCRE') IS NULL
            BEGIN
                ALTER TABLE [dbo].[Dossiers]
                ADD [OCRE] nvarchar(16) NOT NULL
                    CONSTRAINT [DF_Dossiers_OCRE] DEFAULT ('');
            END
            """, cancellationToken);

        // Accept OCRE up to 16 characters without truncating existing organisation codes.
        await _context.Database.ExecuteSqlRawAsync("""
            IF EXISTS (SELECT 1 FROM sys.columns
                       WHERE object_id = OBJECT_ID('dbo.Dossiers') AND name = 'OCRE'
                         AND TYPE_NAME(system_type_id) = 'nvarchar' AND max_length <> 32)
            BEGIN
                IF EXISTS (SELECT 1 FROM [dbo].[Dossiers] WHERE DATALENGTH([OCRE]) > 32)
                    THROW 51001, 'OCRE exceeds 16 characters: reconcile existing organisation codes before migration.', 1;
                ALTER TABLE [dbo].[Dossiers] ALTER COLUMN [OCRE] nvarchar(16) NOT NULL;
            END;

            IF EXISTS (SELECT 1 FROM sys.columns
                       WHERE object_id = OBJECT_ID('dbo.Dossiers') AND name = 'Transitaire'
                         AND TYPE_NAME(system_type_id) = 'nvarchar' AND max_length BETWEEN 1 AND 99)
                ALTER TABLE [dbo].[Dossiers] ALTER COLUMN [Transitaire] nvarchar(50) NULL;
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('dbo.Dossiers', 'Regime') IS NULL
            BEGIN
                ALTER TABLE [dbo].[Dossiers]
                ADD [Regime] nvarchar(10) NOT NULL
                    CONSTRAINT [DF_Dossiers_Regime] DEFAULT ('DI');
            END
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('dbo.Dossiers', 'ModeDeTransport') IS NULL
            BEGIN
                ALTER TABLE [dbo].[Dossiers]
                ADD [ModeDeTransport] nvarchar(3) NULL;
            END

            IF COL_LENGTH('dbo.Dossiers', 'Module') IS NOT NULL
               AND COL_LENGTH('dbo.Dossiers', 'ModeDeTransport') IS NOT NULL
            BEGIN
                EXEC('UPDATE [dbo].[Dossiers]
                      SET [ModeDeTransport] = [Module]
                      WHERE [ModeDeTransport] IS NULL
                        AND [Module] IS NOT NULL');
            END
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('dbo.Dossiers', 'Pcre') IS NULL
            BEGIN
                ALTER TABLE [dbo].[Dossiers]
                ADD [Pcre] nvarchar(max) NULL;
            END
            """, cancellationToken);
    }

    private async Task EnsureCommandeCompatibilityColumnsAsync(CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.Commandes', 'U') IS NOT NULL
               AND COL_LENGTH('dbo.Commandes', 'EcheanceTransfert') IS NULL
            BEGIN
                ALTER TABLE [dbo].[Commandes]
                ADD [EcheanceTransfert] nvarchar(250) NOT NULL
                    CONSTRAINT [DF_Commandes_EcheanceTransfert] DEFAULT N'';
            END
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('dbo.Commandes', 'DomicilAgence') IS NULL
            BEGIN
                ALTER TABLE [dbo].[Commandes]
                ADD [DomicilAgence] nvarchar(250) NULL;
            END
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('dbo.Commandes', 'UniteDeChargement') IS NULL
            BEGIN
                ALTER TABLE [dbo].[Commandes]
                ADD [UniteDeChargement] nvarchar(20) NULL;
            END

            IF COL_LENGTH('dbo.Commandes', 'ModeDeTransport') IS NOT NULL
               AND COL_LENGTH('dbo.Commandes', 'UniteDeChargement') IS NOT NULL
            BEGIN
                EXEC('UPDATE [dbo].[Commandes]
                      SET [UniteDeChargement] = [ModeDeTransport]
                      WHERE [UniteDeChargement] IS NULL
                        AND [ModeDeTransport] IS NOT NULL');
            END
            """, cancellationToken);
    }

    private async Task EnsureDocumentCompatibilityAsync(CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID(N'dbo.Documents', N'U') IS NOT NULL
            BEGIN
                IF COL_LENGTH(N'dbo.Documents', N'Date') IS NULL
                    ALTER TABLE [dbo].[Documents] ADD [Date] datetime2(0) NULL;

                IF COL_LENGTH(N'dbo.Documents', N'Reference') IS NULL
                    ALTER TABLE [dbo].[Documents] ADD [Reference] nvarchar(100) NULL;

                IF COL_LENGTH(N'dbo.Documents', N'TypeDocument') IS NULL
                    ALTER TABLE [dbo].[Documents] ADD [TypeDocument] nvarchar(50) NULL;

                EXEC(N'
                    UPDATE [dbo].[Documents]
                    SET [Date] = COALESCE([Date], [CreerLe], SYSUTCDATETIME()),
                        [Reference] = COALESCE(NULLIF(LTRIM(RTRIM([Reference])), N''''), CONCAT(N''DOC-'', REPLACE(CONVERT(nvarchar(36), [Id]), N''-'', N''''))),
                        [TypeDocument] = COALESCE(NULLIF(LTRIM(RTRIM([TypeDocument])), N''''), N''PIECE_DECLARATION'');
                ');

                ALTER TABLE [dbo].[Documents] ALTER COLUMN [Date] datetime2(0) NOT NULL;
                ALTER TABLE [dbo].[Documents] ALTER COLUMN [Reference] nvarchar(100) NOT NULL;
                ALTER TABLE [dbo].[Documents] ALTER COLUMN [TypeDocument] nvarchar(50) NOT NULL;
            END;
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID(N'dbo.TypesDocuments', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[TypesDocuments] (
                    [Id] uniqueidentifier NOT NULL,
                    [Code] nvarchar(50) NOT NULL,
                    [Libelle] nvarchar(150) NOT NULL,
                    [Actif] bit NOT NULL,
                    [CreerLe] datetime2(0) NOT NULL,
                    [ModifierLe] datetime2(0) NULL,
                    [CreerPar] nvarchar(max) NULL,
                    [ModifierPar] nvarchar(max) NULL,
                    CONSTRAINT [PK_TypesDocuments] PRIMARY KEY ([Id])
                );
            END;

            IF NOT EXISTS (
                SELECT 1 FROM sys.indexes
                WHERE [name] = N'IX_TypesDocuments_Code'
                  AND [object_id] = OBJECT_ID(N'dbo.TypesDocuments'))
                CREATE UNIQUE INDEX [IX_TypesDocuments_Code]
                    ON [dbo].[TypesDocuments] ([Code]);

            MERGE [dbo].[TypesDocuments] AS target
            USING (VALUES
                ('D0C00001-0000-4000-8000-000000000001', N'FACTURE_FOURNISSEUR', N'Facture Fournisseur'),
                ('D0C00002-0000-4000-8000-000000000002', N'NOTE_COLISSAGE', N'Note de colissage'),
                ('D0C00003-0000-4000-8000-000000000003', N'FACTURE_FRET_FRAIS', N'Facture Frêt et frais'),
                ('D0C00004-0000-4000-8000-000000000004', N'AUTORISATION_CHARGEMENT', N'Autorisation de chargement'),
                ('D0C00005-0000-4000-8000-000000000005', N'ATTESTATION_ASSURANCE', N'Attestation Assurance'),
                ('D0C00006-0000-4000-8000-000000000006', N'LICENCE_IMPORTATION', N'Licence d''importation'),
                ('D0C00007-0000-4000-8000-000000000007', N'ATTESTATION_EXONERATION', N'Attestation d''exonération'),
                ('D0C00008-0000-4000-8000-000000000008', N'ATTESTATION_TAUX_REDUIT', N'Attestation Taux réduit'),
                ('D0C00009-0000-4000-8000-000000000009', N'CERTIFICAT_ORIGINE', N'Certificat d''origine'),
                ('D0C00010-0000-4000-8000-000000000010', N'CARTE_GRISE', N'Carte Grise'),
                ('D0C00011-0000-4000-8000-000000000011', N'CERTIFICAT_PHYTOSANITAIRE', N'Certificat Phito-Sanitaire'),
                ('D0C00012-0000-4000-8000-000000000012', N'INVENTAIRE', N'Inventaire'),
                ('D0C00013-0000-4000-8000-000000000013', N'CERTIFICAT_DEMENAGEMENT', N'Certificat de déménagement')
            ) AS source ([Id], [Code], [Libelle])
            ON target.[Code] = source.[Code]
            WHEN MATCHED THEN
                UPDATE SET target.[Libelle] = source.[Libelle], target.[Actif] = 1,
                           target.[ModifierLe] = SYSUTCDATETIME(), target.[ModifierPar] = N'System'
            WHEN NOT MATCHED THEN
                INSERT ([Id], [Code], [Libelle], [Actif], [CreerLe], [ModifierLe], [CreerPar], [ModifierPar])
                VALUES (CONVERT(uniqueidentifier, source.[Id]), source.[Code], source.[Libelle], 1,
                        SYSUTCDATETIME(), SYSUTCDATETIME(), N'System', N'System');
            """, cancellationToken);
    }

    private async Task EnsureAmendmentCompatibilityAsync(CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.Etats', 'U') IS NOT NULL
               AND COL_LENGTH('dbo.Etats', 'Code') IS NOT NULL
               AND COL_LENGTH('dbo.Etats', 'CodeEcran') IS NOT NULL
               AND COL_LENGTH('dbo.Etats', 'CreerLe') IS NOT NULL
            BEGIN
                EXEC(N'
                    IF NOT EXISTS (SELECT 1 FROM [dbo].[Etats] WHERE [Code] = 57)
                    BEGIN
                        INSERT INTO [dbo].[Etats] ([Id], [Code], [Libelle], [Description], [CodeEcran], [Actif], [CreerLe], [ModifierLe], [CreerPar], [ModifierPar])
                        VALUES (''F4E6C12F-8792-4F73-9E23-7F3C4DAB5757'', 57, N''En cours d''''amendement'', N''Declaration ouverte avec amendement actif'', N''ECA'', 1, SYSUTCDATETIME(), NULL, N''System'', NULL);
                    END');
            END
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.Amendements', 'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[Amendements] (
                    [Id] uniqueidentifier NOT NULL,
                    [DossierId] uniqueidentifier NOT NULL,
                    [NumeroAmendement] nvarchar(50) NULL,
                    [TypeAmendement] nvarchar(50) NOT NULL,
                    [Etat] int NOT NULL,
                    [Motif] nvarchar(1000) NULL,
                    [Observation] nvarchar(2000) NULL,
                    [Prorogation] int NULL,
                    [DateDemande] datetime2(0) NOT NULL,
                    [DateValidation] datetime2(0) NULL,
                    [CreerLe] datetime2(0) NOT NULL,
                    [ModifierLe] datetime2(0) NULL,
                    [CreerPar] nvarchar(max) NULL,
                    [ModifierPar] nvarchar(max) NULL,
                    CONSTRAINT [PK_Amendements] PRIMARY KEY ([Id]),
                    CONSTRAINT [FK_Amendements_Dossiers_DossierId] FOREIGN KEY ([DossierId]) REFERENCES [dbo].[Dossiers] ([ID]) ON DELETE NO ACTION
                );
            END
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.Amendements', 'U') IS NOT NULL
               AND COL_LENGTH('dbo.Amendements', 'Prorogation') IS NULL
            BEGIN
                ALTER TABLE [dbo].[Amendements]
                ADD [Prorogation] int NULL;
            END
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.AncienDossiers', 'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[AncienDossiers] (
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
                    CONSTRAINT [FK_AncienDossiers_Amendements_AmendementId] FOREIGN KEY ([AmendementId]) REFERENCES [dbo].[Amendements] ([Id]) ON DELETE CASCADE,
                    CONSTRAINT [FK_AncienDossiers_Dossiers_DossierId] FOREIGN KEY ([DossierId]) REFERENCES [dbo].[Dossiers] ([ID]) ON DELETE NO ACTION
                );
            END
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.HistoriqueAmendements', 'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[HistoriqueAmendements] (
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
                    CONSTRAINT [FK_HistoriqueAmendements_Amendements_AmendementId] FOREIGN KEY ([AmendementId]) REFERENCES [dbo].[Amendements] ([Id]) ON DELETE CASCADE
                );
            END
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.VisaAmendements', 'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[VisaAmendements] (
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
                    CONSTRAINT [FK_VisaAmendements_Amendements_AmendementId] FOREIGN KEY ([AmendementId]) REFERENCES [dbo].[Amendements] ([Id]) ON DELETE CASCADE
                );
            END
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("""
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Amendements_DossierId' AND object_id = OBJECT_ID('dbo.Amendements'))
                CREATE INDEX [IX_Amendements_DossierId] ON [dbo].[Amendements] ([DossierId]);

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Amendements_NumeroAmendement' AND object_id = OBJECT_ID('dbo.Amendements'))
                CREATE UNIQUE INDEX [IX_Amendements_NumeroAmendement] ON [dbo].[Amendements] ([NumeroAmendement]) WHERE [NumeroAmendement] IS NOT NULL;

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AncienDossiers_AmendementId' AND object_id = OBJECT_ID('dbo.AncienDossiers'))
                CREATE UNIQUE INDEX [IX_AncienDossiers_AmendementId] ON [dbo].[AncienDossiers] ([AmendementId]);

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AncienDossiers_DossierId' AND object_id = OBJECT_ID('dbo.AncienDossiers'))
                CREATE INDEX [IX_AncienDossiers_DossierId] ON [dbo].[AncienDossiers] ([DossierId]);

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_HistoriqueAmendements_AmendementId' AND object_id = OBJECT_ID('dbo.HistoriqueAmendements'))
                CREATE INDEX [IX_HistoriqueAmendements_AmendementId] ON [dbo].[HistoriqueAmendements] ([AmendementId]);

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VisaAmendements_AmendementId' AND object_id = OBJECT_ID('dbo.VisaAmendements'))
                CREATE INDEX [IX_VisaAmendements_AmendementId] ON [dbo].[VisaAmendements] ([AmendementId]);
            """, cancellationToken);
    }
    private async Task EnsureCarnetAdresseCompatibilityAsync(CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.CarnetAdresses', 'U') IS NOT NULL
               AND EXISTS (
                   SELECT 1
                   FROM INFORMATION_SCHEMA.COLUMNS
                   WHERE TABLE_SCHEMA = 'dbo'
                     AND TABLE_NAME = 'CarnetAdresses'
                     AND COLUMN_NAME = 'Organisation'
                     AND DATA_TYPE = 'uniqueidentifier')
            BEGIN
                ALTER TABLE [dbo].[CarnetAdresses]
                ALTER COLUMN [Organisation] nvarchar(50) NOT NULL;
            END
            """, cancellationToken);
    }
}






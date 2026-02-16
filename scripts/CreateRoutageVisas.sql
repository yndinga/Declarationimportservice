-- =====================================================
-- Crée la table RoutageVisas.
-- =====================================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RoutageVisas')
BEGIN
    CREATE TABLE [dbo].[RoutageVisas](
        [Id] [uniqueidentifier] NOT NULL DEFAULT NEWSEQUENTIALID(),
        [CodeEtat] [nvarchar](50) NULL,
        [Partenaire] [nvarchar](50) NULL,
        [PositionTarifaire] [nvarchar](50) NULL,
        [ValeurMin] [int] NULL,
        [ValeurMax] [int] NULL,
        [Actif] [bit] NOT NULL,
        CONSTRAINT [PK_RoutageVisas] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    PRINT 'Table RoutageVisas créée.';
END
ELSE
    PRINT 'La table RoutageVisas existe déjà.';
GO

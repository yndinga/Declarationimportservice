-- =====================================================
-- Ajoute la colonne NotifierSMS à la table des dossiers.
-- Exécuter ce script si la migration EF n'a pas été appliquée.
-- =====================================================

-- Si votre table s'appelle "Dossiers" (pluriel, comme dans le DbContext) :
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'dbo.Dossiers') AND name = 'NotifierSMS'
)
BEGIN
    ALTER TABLE [dbo].[Dossiers] ADD [NotifierSMS] nvarchar(max) NULL;
    PRINT 'Colonne NotifierSMS ajoutée à Dossiers.';
END
ELSE
    PRINT 'La colonne NotifierSMS existe déjà sur Dossiers.';
GO

-- Si votre table s'appelle "Dossier" (singulier) :
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'dbo.Dossier') AND name = 'NotifierSMS'
)
BEGIN
    ALTER TABLE [dbo].[Dossier] ADD [NotifierSMS] nvarchar(max) NULL;
    PRINT 'Colonne NotifierSMS ajoutée à Dossier.';
END
ELSE
    PRINT 'La colonne NotifierSMS existe déjà sur Dossier.';
GO

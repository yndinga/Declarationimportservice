-- =====================================================
-- Ajoute la colonne DomicilAgence à la table Commandes.
-- Position logique : après DomicilBanque, avant DomicilNoCompte.
-- Exécuter ce script si la migration EF n'a pas été appliquée.
-- =====================================================
-- Note : En SQL Server, ALTER TABLE ADD ajoute la colonne en fin de table.
--        L'ordre physique n'affecte pas le fonctionnement ; cette précision
--        documente l'ordre logique attendu dans le modèle (DomicilBanque → DomicilAgence → DomicilNoCompte).
-- =====================================================

-- Si votre table s'appelle "Commandes" (pluriel, comme dans le DbContext) :
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'dbo.Commandes') AND name = 'DomicilAgence'
)
BEGIN
    -- DomicilAgence : après DomicilBanque, avant DomicilNoCompte
    ALTER TABLE [dbo].[Commandes] ADD [DomicilAgence] nvarchar(250) NULL;
    PRINT 'Colonne DomicilAgence ajoutée à Commandes (après DomicilBanque).';
END
ELSE
    PRINT 'La colonne DomicilAgence existe déjà sur Commandes.';
GO

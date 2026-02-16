-- =============================================
-- Script SQL SIMPLIFIÉ pour créer le trigger
-- =============================================
-- IMPORTANT : Remplacez [VotreBaseDeDonnees] par le nom de votre base de données
-- =============================================

USE [VotreBaseDeDonnees] -- ⚠️ REMPLACEZ PAR LE NOM DE VOTRE BASE DE DONNÉES
GO

-- =============================================
-- 1. Supprimer le trigger s'il existe déjà
-- =============================================
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals')
BEGIN
    PRINT 'Suppression du trigger existant...';
    DROP TRIGGER trg_UpdateCommandeTotals;
    PRINT 'Trigger supprimé.';
END
GO

-- =============================================
-- 2. Créer le trigger
-- =============================================
PRINT 'Création du trigger...';
GO

CREATE TRIGGER trg_UpdateCommandeTotals
ON LignesCommandes
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Créer une table temporaire pour stocker les CommandeId affectés
    DECLARE @AffectedCommandes TABLE (CommandeId UNIQUEIDENTIFIER);

    -- Collecter les CommandeId des lignes insérées ou modifiées
    INSERT INTO @AffectedCommandes (CommandeId)
    SELECT DISTINCT CommandeId
    FROM inserted;

    -- Collecter les CommandeId des lignes supprimées
    INSERT INTO @AffectedCommandes (CommandeId)
    SELECT DISTINCT CommandeId
    FROM deleted
    WHERE CommandeId NOT IN (SELECT CommandeId FROM @AffectedCommandes);

    -- Mettre à jour les totaux pour chaque commande affectée
    UPDATE Commandes
    SET 
        MasseBrute = ISNULL((
            SELECT SUM(ISNULL(MasseBrute, 0))
            FROM LignesCommandes
            WHERE CommandeId = Commandes.ID
        ), 0),
        MasseNette = ISNULL((
            SELECT SUM(ISNULL(MasseNette, 0))
            FROM LignesCommandes
            WHERE CommandeId = Commandes.ID
        ), 0),
        ValeurDevise = ISNULL((
            SELECT SUM(ISNULL(ValeurDevise, 0))
            FROM LignesCommandes
            WHERE CommandeId = Commandes.ID
        ), 0),
        ValeurFCFA = ISNULL((
            SELECT SUM(ISNULL(ValeurFCFA, 0))
            FROM LignesCommandes
            WHERE CommandeId = Commandes.ID
        ), 0),
        Volume = ISNULL((
            SELECT SUM(ISNULL(Volume, 0))
            FROM LignesCommandes
            WHERE CommandeId = Commandes.ID
        ), 0)
    WHERE ID IN (SELECT CommandeId FROM @AffectedCommandes);
END;
GO

PRINT 'Trigger créé avec succès !';
GO

-- =============================================
-- 3. Recalculer les totaux pour toutes les commandes existantes
-- =============================================
PRINT 'Recalcul des totaux pour les commandes existantes...';
GO

UPDATE Commandes
SET 
    MasseBrute = ISNULL((
        SELECT SUM(ISNULL(MasseBrute, 0))
        FROM LignesCommandes
        WHERE CommandeId = Commandes.ID
    ), 0),
    MasseNette = ISNULL((
        SELECT SUM(ISNULL(MasseNette, 0))
        FROM LignesCommandes
        WHERE CommandeId = Commandes.ID
    ), 0),
    ValeurDevise = ISNULL((
        SELECT SUM(ISNULL(ValeurDevise, 0))
        FROM LignesCommandes
        WHERE CommandeId = Commandes.ID
    ), 0),
    ValeurFCFA = ISNULL((
        SELECT SUM(ISNULL(ValeurFCFA, 0))
        FROM LignesCommandes
        WHERE CommandeId = Commandes.ID
    ), 0),
    Volume = ISNULL((
        SELECT SUM(ISNULL(Volume, 0))
        FROM LignesCommandes
        WHERE CommandeId = Commandes.ID
    ), 0);
GO

DECLARE @NombreCommandes INT = @@ROWCOUNT;
PRINT 'Nombre de commandes mises à jour: ' + CAST(@NombreCommandes AS VARCHAR(10));
GO

-- =============================================
-- 4. Vérifier les résultats
-- =============================================
PRINT '=== Vérification des résultats ===';
GO

-- Vérifier que le trigger existe
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals')
    PRINT '✅ Le trigger existe.';
ELSE
    PRINT '❌ Le trigger n''existe pas.';
GO

-- Afficher quelques commandes avec leurs totaux
SELECT TOP 5
    c.ID,
    c.NoFacture,
    c.MasseBrute,
    c.MasseNette,
    c.ValeurDevise,
    c.ValeurFCFA,
    c.Volume,
    (SELECT COUNT(*) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS NombreLignes
FROM Commandes c
WHERE EXISTS (SELECT 1 FROM LignesCommandes l WHERE l.CommandeId = c.ID)
ORDER BY c.CreerLe DESC;
GO

PRINT '=== Script terminé ===';
GO


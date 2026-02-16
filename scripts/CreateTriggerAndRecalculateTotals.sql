-- =============================================
-- Script SQL pour créer le trigger et recalculer les totaux
-- =============================================
-- Ce script doit être exécuté manuellement dans SQL Server Management Studio
-- ou via une autre interface SQL
-- =============================================

USE [VotreBaseDeDonnees] -- Remplacez par le nom de votre base de données
GO

-- =============================================
-- ÉTAPE 1 : Vérifier si le trigger existe
-- =============================================
PRINT '=== Vérification du trigger ===';
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals')
BEGIN
    PRINT 'Le trigger trg_UpdateCommandeTotals existe déjà.';
    PRINT 'Suppression du trigger existant...';
    DROP TRIGGER trg_UpdateCommandeTotals;
    PRINT 'Trigger supprimé.';
END
ELSE
BEGIN
    PRINT 'Le trigger trg_UpdateCommandeTotals n''existe pas.';
END
GO

-- =============================================
-- ÉTAPE 2 : Créer le trigger
-- =============================================
PRINT '=== Création du trigger ===';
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

PRINT 'Trigger trg_UpdateCommandeTotals créé avec succès.';
GO

-- =============================================
-- ÉTAPE 3 : Recalculer les totaux pour toutes les commandes existantes
-- =============================================
PRINT '=== Recalcul des totaux pour les commandes existantes ===';

-- Vérifier combien de commandes ont des lignes
DECLARE @NombreCommandes INT;
SELECT @NombreCommandes = COUNT(DISTINCT CommandeId) FROM LignesCommandes;
PRINT 'Nombre de commandes avec des lignes: ' + CAST(@NombreCommandes AS VARCHAR(10));

-- Mettre à jour les totaux pour toutes les commandes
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

DECLARE @CommandesMisesAJour INT = @@ROWCOUNT;
PRINT 'Nombre de commandes mises à jour: ' + CAST(@CommandesMisesAJour AS VARCHAR(10));
GO

-- =============================================
-- ÉTAPE 4 : Vérifier les résultats
-- =============================================
PRINT '=== Vérification des résultats ===';

-- Afficher quelques commandes avec leurs totaux
SELECT TOP 10
    c.ID,
    c.NoFacture,
    c.MasseBrute,
    c.MasseNette,
    c.ValeurDevise,
    c.ValeurFCFA,
    c.Volume,
    (SELECT COUNT(*) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS NombreLignes,
    (SELECT ISNULL(SUM(ISNULL(l.MasseBrute, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS MasseBrute_Calcule,
    (SELECT ISNULL(SUM(ISNULL(l.ValeurDevise, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS ValeurDevise_Calcule
FROM Commandes c
WHERE EXISTS (SELECT 1 FROM LignesCommandes l WHERE l.CommandeId = c.ID)
ORDER BY c.CreerLe DESC;

PRINT '=== Script terminé avec succès ===';
GO


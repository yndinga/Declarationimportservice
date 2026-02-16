-- =============================================
-- Script SQL pour vérifier le trigger
-- =============================================

USE [VotreBaseDeDonnees] -- Remplacez par le nom de votre base de données
GO

-- =============================================
-- 1. Vérifier si le trigger existe
-- =============================================
PRINT '=== Vérification du trigger ===';
SELECT 
    name AS NomTrigger,
    is_disabled AS EstDesactive,
    create_date AS DateCreation,
    modify_date AS DateModification,
    parent_class_desc AS TypeParent
FROM sys.triggers
WHERE name = 'trg_UpdateCommandeTotals';

IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals')
BEGIN
    PRINT 'Le trigger trg_UpdateCommandeTotals existe.';
    
    -- Afficher le code du trigger
    PRINT '=== Code du trigger ===';
    SELECT OBJECT_DEFINITION(OBJECT_ID('trg_UpdateCommandeTotals')) AS CodeTrigger;
END
ELSE
BEGIN
    PRINT 'Le trigger trg_UpdateCommandeTotals n''existe pas.';
    PRINT 'Veuillez exécuter le script CreateTriggerAndRecalculateTotals.sql pour créer le trigger.';
END
GO

-- =============================================
-- 2. Vérifier les totaux des commandes
-- =============================================
PRINT '=== Vérification des totaux ===';

-- Compter les commandes avec des lignes
DECLARE @NombreCommandes INT;
SELECT @NombreCommandes = COUNT(DISTINCT CommandeId) FROM LignesCommandes;
PRINT 'Nombre de commandes avec des lignes: ' + CAST(@NombreCommandes AS VARCHAR(10));

-- Compter les commandes avec des totaux non nuls
DECLARE @CommandesAvecTotaux INT;
SELECT @CommandesAvecTotaux = COUNT(*)
FROM Commandes c
WHERE EXISTS (SELECT 1 FROM LignesCommandes l WHERE l.CommandeId = c.ID)
AND (c.MasseBrute IS NOT NULL OR c.MasseNette IS NOT NULL OR c.ValeurDevise IS NOT NULL OR c.ValeurFCFA IS NOT NULL OR c.Volume IS NOT NULL);
PRINT 'Nombre de commandes avec des totaux non nuls: ' + CAST(@CommandesAvecTotaux AS VARCHAR(10));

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
GO

-- =============================================
-- 3. Vérifier la structure de la table Commandes
-- =============================================
PRINT '=== Structure de la table Commandes ===';
SELECT 
    COLUMN_NAME AS NomColonne,
    DATA_TYPE AS TypeDonnees,
    IS_NULLABLE AS Nullable,
    COLUMN_DEFAULT AS ValeurParDefaut
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Commandes'
AND COLUMN_NAME IN ('MasseBrute', 'MasseNette', 'ValeurDevise', 'ValeurFCFA', 'Volume')
ORDER BY ORDINAL_POSITION;
GO


-- Script SQL pour vérifier le trigger
-- =============================================

USE [VotreBaseDeDonnees] -- Remplacez par le nom de votre base de données
GO

-- =============================================
-- 1. Vérifier si le trigger existe
-- =============================================
PRINT '=== Vérification du trigger ===';
SELECT 
    name AS NomTrigger,
    is_disabled AS EstDesactive,
    create_date AS DateCreation,
    modify_date AS DateModification,
    parent_class_desc AS TypeParent
FROM sys.triggers
WHERE name = 'trg_UpdateCommandeTotals';

IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals')
BEGIN
    PRINT 'Le trigger trg_UpdateCommandeTotals existe.';
    
    -- Afficher le code du trigger
    PRINT '=== Code du trigger ===';
    SELECT OBJECT_DEFINITION(OBJECT_ID('trg_UpdateCommandeTotals')) AS CodeTrigger;
END
ELSE
BEGIN
    PRINT 'Le trigger trg_UpdateCommandeTotals n''existe pas.';
    PRINT 'Veuillez exécuter le script CreateTriggerAndRecalculateTotals.sql pour créer le trigger.';
END
GO

-- =============================================
-- 2. Vérifier les totaux des commandes
-- =============================================
PRINT '=== Vérification des totaux ===';

-- Compter les commandes avec des lignes
DECLARE @NombreCommandes INT;
SELECT @NombreCommandes = COUNT(DISTINCT CommandeId) FROM LignesCommandes;
PRINT 'Nombre de commandes avec des lignes: ' + CAST(@NombreCommandes AS VARCHAR(10));

-- Compter les commandes avec des totaux non nuls
DECLARE @CommandesAvecTotaux INT;
SELECT @CommandesAvecTotaux = COUNT(*)
FROM Commandes c
WHERE EXISTS (SELECT 1 FROM LignesCommandes l WHERE l.CommandeId = c.ID)
AND (c.MasseBrute IS NOT NULL OR c.MasseNette IS NOT NULL OR c.ValeurDevise IS NOT NULL OR c.ValeurFCFA IS NOT NULL OR c.Volume IS NOT NULL);
PRINT 'Nombre de commandes avec des totaux non nuls: ' + CAST(@CommandesAvecTotaux AS VARCHAR(10));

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
GO

-- =============================================
-- 3. Vérifier la structure de la table Commandes
-- =============================================
PRINT '=== Structure de la table Commandes ===';
SELECT 
    COLUMN_NAME AS NomColonne,
    DATA_TYPE AS TypeDonnees,
    IS_NULLABLE AS Nullable,
    COLUMN_DEFAULT AS ValeurParDefaut
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Commandes'
AND COLUMN_NAME IN ('MasseBrute', 'MasseNette', 'ValeurDevise', 'ValeurFCFA', 'Volume')
ORDER BY ORDINAL_POSITION;
GO




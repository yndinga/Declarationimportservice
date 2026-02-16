-- Correction des donnees avant migration : colonne Dossiers.Departement -> nvarchar(10) NULL
-- Erreur evitee : "String or binary data would be truncated"
-- A executer sur la base MS_DECLARATION avant de deployer une version qui applique les migrations.

USE MS_DECLARATION;
GO

-- 1. Verifier les lignes ou Departement depasse 10 caracteres ou est vide
SELECT ID, NoDossier, LEN(ISNULL(Departement,'')) AS Longueur, Departement
FROM Dossiers
WHERE LEN(ISNULL(Departement,'')) > 10
   OR RTRIM(ISNULL(Departement,'')) = '';

-- 2. Tronquer a 10 caracteres les codes trop longs (optionnel, adapter selon metier)
-- UPDATE Dossiers SET Departement = LEFT(RTRIM(Departement), 10) WHERE LEN(ISNULL(Departement,'')) > 10;

-- 3. Mettre NULL au lieu de chaine vide si la colonne doit devenir NULL
-- UPDATE Dossiers SET Departement = NULL WHERE RTRIM(ISNULL(Departement,'')) = '';

-- 4. Si la colonne est actuellement nvarchar(max) NOT NULL et que vous voulez nvarchar(10) NULL :
--    Supprimer la FK si elle existe, puis alterer la colonne manuellement :
/*
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Dossiers_Departements_Departement')
    ALTER TABLE Dossiers DROP CONSTRAINT FK_Dossiers_Departements_Departement;

ALTER TABLE Dossiers ALTER COLUMN Departement nvarchar(10) NULL;

-- Recreer la FK
ALTER TABLE Dossiers ADD CONSTRAINT FK_Dossiers_Departements_Departement
    FOREIGN KEY (Departement) REFERENCES Departements(Code);
*/

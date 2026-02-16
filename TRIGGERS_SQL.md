# 📋 Triggers SQL pour le Calcul des Totaux de Commande

## 🎯 **Objectif**

Les triggers SQL calculent automatiquement les champs suivants dans la table `Commandes` à partir de la somme des valeurs dans `LignesCommandes` :

- `MasseBrute` = `SUM(LignesCommandes.MasseBrute)`
- `MasseNette` = `SUM(LignesCommandes.MasseNette)`
- `ValeurDevise` = `SUM(LignesCommandes.ValeurDevise)`
- `ValeurFCFA` = `SUM(LignesCommandes.ValeurFCFA)`
- `Volume` = `SUM(LignesCommandes.Volume)`

## 🔧 **Script SQL du Trigger**

### **Trigger : `trg_UpdateCommandeTotals`**

```sql
-- Supprimer le trigger s'il existe déjà
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals')
    DROP TRIGGER trg_UpdateCommandeTotals;
GO

-- Créer le trigger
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
```

## 📝 **Explication du Trigger**

### **1. Déclenchement**
Le trigger se déclenche **après** chaque opération `INSERT`, `UPDATE` ou `DELETE` sur la table `LignesCommandes`.

### **2. Table Temporaire**
Une table temporaire `@AffectedCommandes` stocke les `CommandeId` des commandes affectées pour éviter de recalculer plusieurs fois la même commande.

### **3. Collecte des Commandes Affectées**
- Les `CommandeId` des lignes **insérées** ou **modifiées** sont collectés depuis la table `inserted`.
- Les `CommandeId` des lignes **supprimées** sont collectés depuis la table `deleted`.
- Les doublons sont évités avec `DISTINCT` et `NOT IN`.

### **4. Calcul des Totaux**
Pour chaque commande affectée, les totaux sont calculés en utilisant :
- `SUM(ISNULL(Champ, 0))` pour gérer les valeurs NULL
- `ISNULL(..., 0)` pour retourner 0 si aucune ligne n'existe

### **5. Mise à Jour**
Les totaux sont mis à jour dans la table `Commandes` pour toutes les commandes affectées.

## ✅ **Avantages**

1. ✅ **Cohérence garantie** : Les totaux sont toujours à jour, même lors d'un SELECT direct
2. ✅ **Performance** : Le calcul est effectué par la base de données (optimisé)
3. ✅ **Automatique** : Pas besoin de rappeler la méthode de calcul dans l'application
4. ✅ **Atomicité** : Le calcul se fait dans la même transaction
5. ✅ **Efficacité réseau** : Pas besoin de charger les lignes en mémoire

## ⚠️ **Points d'Attention**

1. ⚠️ **Performance sur gros volumes** : Si une commande a des milliers de lignes, le trigger peut être lent
2. ⚠️ **Débogage** : Plus difficile à déboguer que le code C#
3. ⚠️ **Portabilité** : Spécifique à SQL Server
4. ⚠️ **Tests** : Nécessite une base de données pour tester

## 🔄 **Migration EF Core**

Le trigger est créé automatiquement lors de l'application de la migration `20250125000000_AddTriggersForCommandeTotals`.

### **Appliquer la migration :**

```bash
dotnet ef database update --context DossierDbContext
```

### **Rollback la migration :**

```bash
dotnet ef database update <PreviousMigration> --context DossierDbContext
```

## 📊 **Test du Trigger**

### **Test 1 : INSERT**

```sql
-- Insérer une ligne de commande
INSERT INTO LignesCommandes (ID, CommandeId, NoLigne, PositionTarifaire, Designation, Marque, Colisage, MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume, CreerLe, ModifierLe)
VALUES (NEWID(), 'COMMANDE_ID', 1, 123456, 'Produit Test', 'Marque Test', 'Colisage Test', 100.5, 90.5, 1000.00, 600000.00, 50.0, GETDATE(), GETDATE());

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';
```

### **Test 2 : UPDATE**

```sql
-- Modifier une ligne de commande
UPDATE LignesCommandes
SET MasseBrute = 200.5, ValeurDevise = 2000.00
WHERE ID = 'LIGNE_ID';

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';
```

### **Test 3 : DELETE**

```sql
-- Supprimer une ligne de commande
DELETE FROM LignesCommandes
WHERE ID = 'LIGNE_ID';

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';
```

## 🛠️ **Maintenance**

### **Vérifier que le trigger existe :**

```sql
SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';
```

### **Voir le code du trigger :**

```sql
SELECT OBJECT_DEFINITION(OBJECT_ID('trg_UpdateCommandeTotals'));
```

### **Supprimer le trigger :**

```sql
DROP TRIGGER trg_UpdateCommandeTotals;
```

## 🔍 **Vérification des Données**

### **Vérifier que les totaux sont corrects :**

```sql
-- Comparer les totaux calculés avec les sommes des lignes
SELECT 
    c.ID,
    c.MasseBrute AS MasseBrute_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.MasseBrute, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS MasseBrute_Calcule,
    c.ValeurDevise AS ValeurDevise_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.ValeurDevise, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS ValeurDevise_Calcule
FROM Commandes c
WHERE c.ID IN (SELECT DISTINCT CommandeId FROM LignesCommandes);
```

## 📚 **Références**

- [SQL Server Triggers Documentation](https://docs.microsoft.com/en-us/sql/relational-databases/triggers/create-dml-triggers)
- [EF Core Migrations Documentation](https://docs.microsoft.com/en-us/ef/core/managing-schemas/migrations/)



## 🎯 **Objectif**

Les triggers SQL calculent automatiquement les champs suivants dans la table `Commandes` à partir de la somme des valeurs dans `LignesCommandes` :

- `MasseBrute` = `SUM(LignesCommandes.MasseBrute)`
- `MasseNette` = `SUM(LignesCommandes.MasseNette)`
- `ValeurDevise` = `SUM(LignesCommandes.ValeurDevise)`
- `ValeurFCFA` = `SUM(LignesCommandes.ValeurFCFA)`
- `Volume` = `SUM(LignesCommandes.Volume)`

## 🔧 **Script SQL du Trigger**

### **Trigger : `trg_UpdateCommandeTotals`**

```sql
-- Supprimer le trigger s'il existe déjà
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals')
    DROP TRIGGER trg_UpdateCommandeTotals;
GO

-- Créer le trigger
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
```

## 📝 **Explication du Trigger**

### **1. Déclenchement**
Le trigger se déclenche **après** chaque opération `INSERT`, `UPDATE` ou `DELETE` sur la table `LignesCommandes`.

### **2. Table Temporaire**
Une table temporaire `@AffectedCommandes` stocke les `CommandeId` des commandes affectées pour éviter de recalculer plusieurs fois la même commande.

### **3. Collecte des Commandes Affectées**
- Les `CommandeId` des lignes **insérées** ou **modifiées** sont collectés depuis la table `inserted`.
- Les `CommandeId` des lignes **supprimées** sont collectés depuis la table `deleted`.
- Les doublons sont évités avec `DISTINCT` et `NOT IN`.

### **4. Calcul des Totaux**
Pour chaque commande affectée, les totaux sont calculés en utilisant :
- `SUM(ISNULL(Champ, 0))` pour gérer les valeurs NULL
- `ISNULL(..., 0)` pour retourner 0 si aucune ligne n'existe

### **5. Mise à Jour**
Les totaux sont mis à jour dans la table `Commandes` pour toutes les commandes affectées.

## ✅ **Avantages**

1. ✅ **Cohérence garantie** : Les totaux sont toujours à jour, même lors d'un SELECT direct
2. ✅ **Performance** : Le calcul est effectué par la base de données (optimisé)
3. ✅ **Automatique** : Pas besoin de rappeler la méthode de calcul dans l'application
4. ✅ **Atomicité** : Le calcul se fait dans la même transaction
5. ✅ **Efficacité réseau** : Pas besoin de charger les lignes en mémoire

## ⚠️ **Points d'Attention**

1. ⚠️ **Performance sur gros volumes** : Si une commande a des milliers de lignes, le trigger peut être lent
2. ⚠️ **Débogage** : Plus difficile à déboguer que le code C#
3. ⚠️ **Portabilité** : Spécifique à SQL Server
4. ⚠️ **Tests** : Nécessite une base de données pour tester

## 🔄 **Migration EF Core**

Le trigger est créé automatiquement lors de l'application de la migration `20250125000000_AddTriggersForCommandeTotals`.

### **Appliquer la migration :**

```bash
dotnet ef database update --context DossierDbContext
```

### **Rollback la migration :**

```bash
dotnet ef database update <PreviousMigration> --context DossierDbContext
```

## 📊 **Test du Trigger**

### **Test 1 : INSERT**

```sql
-- Insérer une ligne de commande
INSERT INTO LignesCommandes (ID, CommandeId, NoLigne, PositionTarifaire, Designation, Marque, Colisage, MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume, CreerLe, ModifierLe)
VALUES (NEWID(), 'COMMANDE_ID', 1, 123456, 'Produit Test', 'Marque Test', 'Colisage Test', 100.5, 90.5, 1000.00, 600000.00, 50.0, GETDATE(), GETDATE());

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';
```

### **Test 2 : UPDATE**

```sql
-- Modifier une ligne de commande
UPDATE LignesCommandes
SET MasseBrute = 200.5, ValeurDevise = 2000.00
WHERE ID = 'LIGNE_ID';

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';
```

### **Test 3 : DELETE**

```sql
-- Supprimer une ligne de commande
DELETE FROM LignesCommandes
WHERE ID = 'LIGNE_ID';

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';
```

## 🛠️ **Maintenance**

### **Vérifier que le trigger existe :**

```sql
SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';
```

### **Voir le code du trigger :**

```sql
SELECT OBJECT_DEFINITION(OBJECT_ID('trg_UpdateCommandeTotals'));
```

### **Supprimer le trigger :**

```sql
DROP TRIGGER trg_UpdateCommandeTotals;
```

## 🔍 **Vérification des Données**

### **Vérifier que les totaux sont corrects :**

```sql
-- Comparer les totaux calculés avec les sommes des lignes
SELECT 
    c.ID,
    c.MasseBrute AS MasseBrute_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.MasseBrute, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS MasseBrute_Calcule,
    c.ValeurDevise AS ValeurDevise_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.ValeurDevise, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS ValeurDevise_Calcule
FROM Commandes c
WHERE c.ID IN (SELECT DISTINCT CommandeId FROM LignesCommandes);
```

## 📚 **Références**

- [SQL Server Triggers Documentation](https://docs.microsoft.com/en-us/sql/relational-databases/triggers/create-dml-triggers)
- [EF Core Migrations Documentation](https://docs.microsoft.com/en-us/ef/core/managing-schemas/migrations/)




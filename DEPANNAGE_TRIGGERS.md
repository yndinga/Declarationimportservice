# 🆘 Dépannage : Triggers SQL

## ❌ **Problème : Je ne vois rien dans les procédures stockées**

### **Explication**

Les **triggers SQL Server** ne sont **PAS** dans les procédures stockées ! Ce sont deux choses différentes :

| Type | Emplacement dans SSMS | Exécution |
|------|----------------------|-----------|
| **Trigger** | Tables → NomTable → Triggers | Automatique lors d'INSERT/UPDATE/DELETE |
| **Procédure stockée** | Programmability → Stored Procedures | Manuelle avec `EXEC NomProcedure` |

### **Où trouver les triggers dans SQL Server Management Studio ?**

1. **Ouvrez SQL Server Management Studio (SSMS)**
2. **Connectez-vous à votre serveur SQL Server**
3. **Naviguez vers votre base de données** :
   ```
   VotreServeur
   └── Databases
       └── VotreBaseDeDonnees
           └── Tables
               └── LignesCommandes
                   └── Triggers
                       └── trg_UpdateCommandeTotals
   ```

4. **Vous devriez voir le trigger `trg_UpdateCommandeTotals` dans la liste des triggers**

### **Vérifier les triggers avec SQL**

```sql
-- Vérifier tous les triggers de la base de données
SELECT 
    name AS NomTrigger,
    is_disabled AS EstDesactive,
    create_date AS DateCreation,
    modify_date AS DateModification,
    parent_class_desc AS TypeParent
FROM sys.triggers
WHERE parent_class_desc = 'OBJECT_OR_COLUMN'
ORDER BY name;

-- Vérifier le trigger spécifique
SELECT * 
FROM sys.triggers 
WHERE name = 'trg_UpdateCommandeTotals';
```

---

## ❌ **Problème : Je ne vois rien dans les commandes (totaux NULL)**

### **Causes possibles**

1. **Le trigger n'existe pas** : La migration n'a pas été appliquée
2. **Les totaux n'ont pas été recalculés** : Les commandes existantes n'ont pas été mises à jour
3. **Les lignes n'ont pas de valeurs** : Les champs `MasseBrute`, `MasseNette`, etc. sont NULL dans `LignesCommandes`

### **Solutions**

#### **Solution 1 : Vérifier si le trigger existe**

```sql
-- Vérifier si le trigger existe
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals')
    PRINT 'Le trigger existe.';
ELSE
    PRINT 'Le trigger n''existe pas.';
```

**Si le trigger n'existe pas :**
- Exécutez le script `scripts/CreateTriggerAndRecalculateTotals.sql`
- Voir la section "Créer le trigger manuellement" ci-dessous

#### **Solution 2 : Recalculer les totaux pour les commandes existantes**

```sql
-- Recalculer les totaux pour toutes les commandes existantes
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
```

#### **Solution 3 : Vérifier que les lignes ont des valeurs**

```sql
-- Vérifier que les lignes ont des valeurs non NULL
SELECT 
    CommandeId,
    COUNT(*) AS NombreLignes,
    SUM(ISNULL(MasseBrute, 0)) AS SommeMasseBrute,
    SUM(ISNULL(MasseNette, 0)) AS SommeMasseNette,
    SUM(ISNULL(ValeurDevise, 0)) AS SommeValeurDevise,
    SUM(ISNULL(ValeurFCFA, 0)) AS SommeValeurFCFA,
    SUM(ISNULL(Volume, 0)) AS SommeVolume
FROM LignesCommandes
GROUP BY CommandeId;
```

---

## 🚀 **Solution Rapide : Créer le Trigger Manuellement**

### **Étape 1 : Ouvrir SQL Server Management Studio**

1. Ouvrez **SQL Server Management Studio (SSMS)**
2. Connectez-vous à votre serveur SQL Server
3. Sélectionnez votre base de données

### **Étape 2 : Exécuter le Script SQL**

1. Ouvrez le fichier `scripts/CreateTriggerAndRecalculateTotals.sql`
2. **Modifiez le nom de la base de données** dans le script :
   ```sql
   USE [VotreBaseDeDonnees] -- Remplacez par le nom de votre base de données
   ```
3. Exécutez le script (F5 ou bouton "Execute")

### **Étape 3 : Vérifier les Résultats**

1. Ouvrez le fichier `scripts/VerifierTrigger.sql`
2. **Modifiez le nom de la base de données** dans le script
3. Exécutez le script (F5 ou bouton "Execute")
4. Vérifiez que :
   - Le trigger existe
   - Les totaux sont calculés
   - Les valeurs sont correctes

---

## 📋 **Checklist de Vérification**

### **1. Vérifier que le trigger existe**

```sql
-- Vérifier que le trigger existe
SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';
```

**Résultat attendu :** Une ligne avec le nom `trg_UpdateCommandeTotals`

### **2. Vérifier que le trigger n'est pas désactivé**

```sql
-- Vérifier que le trigger n'est pas désactivé
SELECT is_disabled FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';
```

**Résultat attendu :** `0` (le trigger est activé)

### **3. Vérifier que les totaux sont calculés**

```sql
-- Vérifier que les totaux sont calculés
SELECT 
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
```

**Résultat attendu :** Les totaux doivent être calculés (non NULL)

### **4. Vérifier que les totaux correspondent aux sommes des lignes**

```sql
-- Comparer les totaux avec les sommes des lignes
SELECT 
    c.ID,
    c.MasseBrute AS MasseBrute_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.MasseBrute, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS MasseBrute_Calcule,
    c.ValeurDevise AS ValeurDevise_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.ValeurDevise, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS ValeurDevise_Calcule
FROM Commandes c
WHERE EXISTS (SELECT 1 FROM LignesCommandes l WHERE l.CommandeId = c.ID);
```

**Résultat attendu :** `MasseBrute_Commande` = `MasseBrute_Calcule` et `ValeurDevise_Commande` = `ValeurDevise_Calcule`

---

## 🔧 **Appliquer la Migration EF Core**

### **Si la migration n'a pas été appliquée**

1. **Ouvrez un terminal**
2. **Naviguez vers le projet Infrastructure** :
   ```bash
   cd D:\dev_netcore\microservice\DeclarationImportationService\src\DeclarationImportationService.Infrastructure
   ```
3. **Appliquez la migration** :
   ```bash
   dotnet ef database update --context DossierDbContext
   ```

### **Vérifier les migrations appliquées**

```sql
-- Vérifier les migrations appliquées
SELECT * FROM __EFMigrationsHistory
ORDER BY MigrationId DESC;
```

**Résultat attendu :** Une ligne avec `MigrationId = '20250125000000_AddTriggersForCommandeTotals'`

---

## 🆘 **Si Rien Ne Fonctionne**

### **Option 1 : Créer le trigger manuellement**

1. Ouvrez **SQL Server Management Studio**
2. Exécutez le script `scripts/CreateTriggerAndRecalculateTotals.sql`
3. Vérifiez que le trigger existe avec `scripts/VerifierTrigger.sql`

### **Option 2 : Recalculer les totaux manuellement**

```sql
-- Recalculer les totaux pour toutes les commandes
UPDATE Commandes
SET 
    MasseBrute = ISNULL((SELECT SUM(ISNULL(MasseBrute, 0)) FROM LignesCommandes WHERE CommandeId = Commandes.ID), 0),
    MasseNette = ISNULL((SELECT SUM(ISNULL(MasseNette, 0)) FROM LignesCommandes WHERE CommandeId = Commandes.ID), 0),
    ValeurDevise = ISNULL((SELECT SUM(ISNULL(ValeurDevise, 0)) FROM LignesCommandes WHERE CommandeId = Commandes.ID), 0),
    ValeurFCFA = ISNULL((SELECT SUM(ISNULL(ValeurFCFA, 0)) FROM LignesCommandes WHERE CommandeId = Commandes.ID), 0),
    Volume = ISNULL((SELECT SUM(ISNULL(Volume, 0)) FROM LignesCommandes WHERE CommandeId = Commandes.ID), 0);
```

### **Option 3 : Contacter le support**

Si rien ne fonctionne, fournissez :
1. Les résultats de `SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`
2. Les résultats de `SELECT TOP 5 * FROM Commandes WHERE EXISTS (SELECT 1 FROM LignesCommandes l WHERE l.CommandeId = Commandes.ID);`
3. Les erreurs éventuelles dans les logs SQL Server

---

## 📚 **Références**

- **scripts/CreateTriggerAndRecalculateTotals.sql** : Script principal pour créer le trigger
- **scripts/VerifierTrigger.sql** : Script pour vérifier le trigger
- **scripts/README_SCRIPTS_SQL.md** : Documentation des scripts SQL
- **TRIGGERS_SQL.md** : Documentation complète du trigger SQL
- **IMPLEMENTATION_TRIGGERS.md** : Guide d'implémentation



## ❌ **Problème : Je ne vois rien dans les procédures stockées**

### **Explication**

Les **triggers SQL Server** ne sont **PAS** dans les procédures stockées ! Ce sont deux choses différentes :

| Type | Emplacement dans SSMS | Exécution |
|------|----------------------|-----------|
| **Trigger** | Tables → NomTable → Triggers | Automatique lors d'INSERT/UPDATE/DELETE |
| **Procédure stockée** | Programmability → Stored Procedures | Manuelle avec `EXEC NomProcedure` |

### **Où trouver les triggers dans SQL Server Management Studio ?**

1. **Ouvrez SQL Server Management Studio (SSMS)**
2. **Connectez-vous à votre serveur SQL Server**
3. **Naviguez vers votre base de données** :
   ```
   VotreServeur
   └── Databases
       └── VotreBaseDeDonnees
           └── Tables
               └── LignesCommandes
                   └── Triggers
                       └── trg_UpdateCommandeTotals
   ```

4. **Vous devriez voir le trigger `trg_UpdateCommandeTotals` dans la liste des triggers**

### **Vérifier les triggers avec SQL**

```sql
-- Vérifier tous les triggers de la base de données
SELECT 
    name AS NomTrigger,
    is_disabled AS EstDesactive,
    create_date AS DateCreation,
    modify_date AS DateModification,
    parent_class_desc AS TypeParent
FROM sys.triggers
WHERE parent_class_desc = 'OBJECT_OR_COLUMN'
ORDER BY name;

-- Vérifier le trigger spécifique
SELECT * 
FROM sys.triggers 
WHERE name = 'trg_UpdateCommandeTotals';
```

---

## ❌ **Problème : Je ne vois rien dans les commandes (totaux NULL)**

### **Causes possibles**

1. **Le trigger n'existe pas** : La migration n'a pas été appliquée
2. **Les totaux n'ont pas été recalculés** : Les commandes existantes n'ont pas été mises à jour
3. **Les lignes n'ont pas de valeurs** : Les champs `MasseBrute`, `MasseNette`, etc. sont NULL dans `LignesCommandes`

### **Solutions**

#### **Solution 1 : Vérifier si le trigger existe**

```sql
-- Vérifier si le trigger existe
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals')
    PRINT 'Le trigger existe.';
ELSE
    PRINT 'Le trigger n''existe pas.';
```

**Si le trigger n'existe pas :**
- Exécutez le script `scripts/CreateTriggerAndRecalculateTotals.sql`
- Voir la section "Créer le trigger manuellement" ci-dessous

#### **Solution 2 : Recalculer les totaux pour les commandes existantes**

```sql
-- Recalculer les totaux pour toutes les commandes existantes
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
```

#### **Solution 3 : Vérifier que les lignes ont des valeurs**

```sql
-- Vérifier que les lignes ont des valeurs non NULL
SELECT 
    CommandeId,
    COUNT(*) AS NombreLignes,
    SUM(ISNULL(MasseBrute, 0)) AS SommeMasseBrute,
    SUM(ISNULL(MasseNette, 0)) AS SommeMasseNette,
    SUM(ISNULL(ValeurDevise, 0)) AS SommeValeurDevise,
    SUM(ISNULL(ValeurFCFA, 0)) AS SommeValeurFCFA,
    SUM(ISNULL(Volume, 0)) AS SommeVolume
FROM LignesCommandes
GROUP BY CommandeId;
```

---

## 🚀 **Solution Rapide : Créer le Trigger Manuellement**

### **Étape 1 : Ouvrir SQL Server Management Studio**

1. Ouvrez **SQL Server Management Studio (SSMS)**
2. Connectez-vous à votre serveur SQL Server
3. Sélectionnez votre base de données

### **Étape 2 : Exécuter le Script SQL**

1. Ouvrez le fichier `scripts/CreateTriggerAndRecalculateTotals.sql`
2. **Modifiez le nom de la base de données** dans le script :
   ```sql
   USE [VotreBaseDeDonnees] -- Remplacez par le nom de votre base de données
   ```
3. Exécutez le script (F5 ou bouton "Execute")

### **Étape 3 : Vérifier les Résultats**

1. Ouvrez le fichier `scripts/VerifierTrigger.sql`
2. **Modifiez le nom de la base de données** dans le script
3. Exécutez le script (F5 ou bouton "Execute")
4. Vérifiez que :
   - Le trigger existe
   - Les totaux sont calculés
   - Les valeurs sont correctes

---

## 📋 **Checklist de Vérification**

### **1. Vérifier que le trigger existe**

```sql
-- Vérifier que le trigger existe
SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';
```

**Résultat attendu :** Une ligne avec le nom `trg_UpdateCommandeTotals`

### **2. Vérifier que le trigger n'est pas désactivé**

```sql
-- Vérifier que le trigger n'est pas désactivé
SELECT is_disabled FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';
```

**Résultat attendu :** `0` (le trigger est activé)

### **3. Vérifier que les totaux sont calculés**

```sql
-- Vérifier que les totaux sont calculés
SELECT 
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
```

**Résultat attendu :** Les totaux doivent être calculés (non NULL)

### **4. Vérifier que les totaux correspondent aux sommes des lignes**

```sql
-- Comparer les totaux avec les sommes des lignes
SELECT 
    c.ID,
    c.MasseBrute AS MasseBrute_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.MasseBrute, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS MasseBrute_Calcule,
    c.ValeurDevise AS ValeurDevise_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.ValeurDevise, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS ValeurDevise_Calcule
FROM Commandes c
WHERE EXISTS (SELECT 1 FROM LignesCommandes l WHERE l.CommandeId = c.ID);
```

**Résultat attendu :** `MasseBrute_Commande` = `MasseBrute_Calcule` et `ValeurDevise_Commande` = `ValeurDevise_Calcule`

---

## 🔧 **Appliquer la Migration EF Core**

### **Si la migration n'a pas été appliquée**

1. **Ouvrez un terminal**
2. **Naviguez vers le projet Infrastructure** :
   ```bash
   cd D:\dev_netcore\microservice\DeclarationImportationService\src\DeclarationImportationService.Infrastructure
   ```
3. **Appliquez la migration** :
   ```bash
   dotnet ef database update --context DossierDbContext
   ```

### **Vérifier les migrations appliquées**

```sql
-- Vérifier les migrations appliquées
SELECT * FROM __EFMigrationsHistory
ORDER BY MigrationId DESC;
```

**Résultat attendu :** Une ligne avec `MigrationId = '20250125000000_AddTriggersForCommandeTotals'`

---

## 🆘 **Si Rien Ne Fonctionne**

### **Option 1 : Créer le trigger manuellement**

1. Ouvrez **SQL Server Management Studio**
2. Exécutez le script `scripts/CreateTriggerAndRecalculateTotals.sql`
3. Vérifiez que le trigger existe avec `scripts/VerifierTrigger.sql`

### **Option 2 : Recalculer les totaux manuellement**

```sql
-- Recalculer les totaux pour toutes les commandes
UPDATE Commandes
SET 
    MasseBrute = ISNULL((SELECT SUM(ISNULL(MasseBrute, 0)) FROM LignesCommandes WHERE CommandeId = Commandes.ID), 0),
    MasseNette = ISNULL((SELECT SUM(ISNULL(MasseNette, 0)) FROM LignesCommandes WHERE CommandeId = Commandes.ID), 0),
    ValeurDevise = ISNULL((SELECT SUM(ISNULL(ValeurDevise, 0)) FROM LignesCommandes WHERE CommandeId = Commandes.ID), 0),
    ValeurFCFA = ISNULL((SELECT SUM(ISNULL(ValeurFCFA, 0)) FROM LignesCommandes WHERE CommandeId = Commandes.ID), 0),
    Volume = ISNULL((SELECT SUM(ISNULL(Volume, 0)) FROM LignesCommandes WHERE CommandeId = Commandes.ID), 0);
```

### **Option 3 : Contacter le support**

Si rien ne fonctionne, fournissez :
1. Les résultats de `SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`
2. Les résultats de `SELECT TOP 5 * FROM Commandes WHERE EXISTS (SELECT 1 FROM LignesCommandes l WHERE l.CommandeId = Commandes.ID);`
3. Les erreurs éventuelles dans les logs SQL Server

---

## 📚 **Références**

- **scripts/CreateTriggerAndRecalculateTotals.sql** : Script principal pour créer le trigger
- **scripts/VerifierTrigger.sql** : Script pour vérifier le trigger
- **scripts/README_SCRIPTS_SQL.md** : Documentation des scripts SQL
- **TRIGGERS_SQL.md** : Documentation complète du trigger SQL
- **IMPLEMENTATION_TRIGGERS.md** : Guide d'implémentation




# 🎯 Implémentation des Triggers SQL pour le Calcul des Totaux

## ✅ **Modifications Effectuées**

### **1. Modèle Commande** ✅
- **Fichier** : `src/DeclarationImportationService.Domain/Models/Commande.cs`
- **Changement** : Retiré `[DatabaseGenerated(DatabaseGeneratedOption.Computed)]` des champs :
  - `MasseBrute`
  - `MasseNette`
  - `ValeurDevise`
  - `ValeurFCFA`
  - `Volume`
- **Raison** : Ces champs sont maintenant calculés par les triggers SQL, mais **persistés** dans la base de données pour être disponibles lors d'un SELECT direct.

### **2. Code C#** ✅
- **Fichiers nettoyés** :
  - `CreateLigneCommandeCommandHandler.cs` : Retiré le code de calcul des totaux
  - `LigneService.cs` : Retiré les méthodes `RecalculateCommandeTotalsAsync` et `CalculateCommandeTotals`
  - `CommandeService.cs` : Retiré la méthode `CalculateCommandeTotals`
- **Raison** : Les totaux sont maintenant calculés automatiquement par les triggers SQL, pas besoin de calculer manuellement.

### **3. Migration EF Core** ✅
- **Fichier** : `src/DeclarationImportationService.Infrastructure/Migrations/20250125000000_AddTriggersForCommandeTotals.cs`
- **Contenu** : Création du trigger `trg_UpdateCommandeTotals` qui :
  - Se déclenche après `INSERT`, `UPDATE` ou `DELETE` sur `LignesCommandes`
  - Recalcule automatiquement les totaux de la commande associée
  - Met à jour les champs `MasseBrute`, `MasseNette`, `ValeurDevise`, `ValeurFCFA`, `Volume` dans la table `Commandes`

### **4. Documentation** ✅
- **Fichiers créés** :
  - `TRIGGERS_SQL.md` : Documentation complète du trigger SQL
  - `IMPLEMENTATION_TRIGGERS.md` : Ce fichier (guide d'implémentation)

---

## 🚀 **Application de la Migration**

### **Étape 1 : Appliquer la Migration**

```bash
# Naviguer vers le projet Infrastructure
cd D:\dev_netcore\microservice\DeclarationImportationService\src\DeclarationImportationService.Infrastructure

# Appliquer la migration
dotnet ef database update --context DossierDbContext
```

### **Étape 2 : Vérifier que le Trigger est Créé**

```sql
-- Vérifier que le trigger existe
SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';

-- Voir le code du trigger
SELECT OBJECT_DEFINITION(OBJECT_ID('trg_UpdateCommandeTotals'));
```

### **Étape 3 : Tester le Trigger**

```sql
-- Test 1 : INSERT
-- Insérer une ligne de commande
INSERT INTO LignesCommandes (ID, CommandeId, NoLigne, PositionTarifaire, Designation, Marque, Colisage, MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume, CreerLe, ModifierLe)
VALUES (NEWID(), 'COMMANDE_ID', 1, 123456, 'Produit Test', 'Marque Test', 'Colisage Test', 100.5, 90.5, 1000.00, 600000.00, 50.0, GETDATE(), GETDATE());

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';

-- Test 2 : UPDATE
-- Modifier une ligne de commande
UPDATE LignesCommandes
SET MasseBrute = 200.5, ValeurDevise = 2000.00
WHERE ID = 'LIGNE_ID';

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';

-- Test 3 : DELETE
-- Supprimer une ligne de commande
DELETE FROM LignesCommandes
WHERE ID = 'LIGNE_ID';

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';
```

---

## 📋 **Vérification des Données**

### **Vérifier que les Totaux sont Corrects**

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

---

## ⚠️ **Points d'Attention**

### **1. ModelSnapshot EF Core**

Le `DossierDbContextModelSnapshot.cs` contient encore `ValueGeneratedOnAddOrUpdate()` pour les champs calculés. **C'est normal** car le snapshot reflète l'état avant la migration.

**Solution** : Lors de la prochaine migration générée par EF Core, le snapshot sera automatiquement mis à jour pour refléter que ces champs ne sont plus des colonnes calculées.

### **2. Migration Manuelle**

La migration `20250125000000_AddTriggersForCommandeTotals` a été créée **manuellement** car EF Core ne peut pas générer automatiquement les triggers SQL.

**Important** : Si vous devez créer une nouvelle migration après celle-ci, EF Core devrait détecter que les champs ne sont plus des colonnes calculées et mettre à jour le snapshot automatiquement.

### **3. Rollback de la Migration**

Pour rollback la migration :

```bash
# Rollback vers la migration précédente
dotnet ef database update 20250723195008_UpdateLigneCommandeFields --context DossierDbContext
```

Le trigger sera automatiquement supprimé lors du rollback grâce à la méthode `Down()` de la migration.

---

## 🔍 **Vérification Post-Migration**

### **1. Vérifier que le Trigger Existe**

```sql
SELECT 
    name,
    is_disabled,
    create_date,
    modify_date
FROM sys.triggers
WHERE name = 'trg_UpdateCommandeTotals';
```

### **2. Vérifier que les Champs sont Persistés**

```sql
-- Vérifier que les champs ne sont pas des colonnes calculées
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Commandes'
AND COLUMN_NAME IN ('MasseBrute', 'MasseNette', 'ValeurDevise', 'ValeurFCFA', 'Volume');
```

### **3. Tester avec l'Application**

```bash
# Démarrer l'application
dotnet run --project src/DeclarationImportationService.Api

# Tester l'API
# 1. Créer une commande
# 2. Ajouter une ligne de commande
# 3. Vérifier que les totaux sont calculés automatiquement
# 4. Modifier une ligne de commande
# 5. Vérifier que les totaux sont recalculés
# 6. Supprimer une ligne de commande
# 7. Vérifier que les totaux sont recalculés
```

---

## ✅ **Résultat Attendu**

Après l'application de la migration :

1. ✅ Le trigger `trg_UpdateCommandeTotals` est créé dans la base de données
2. ✅ Les champs `MasseBrute`, `MasseNette`, `ValeurDevise`, `ValeurFCFA`, `Volume` sont **persistés** dans la table `Commandes`
3. ✅ Les totaux sont **automatiquement calculés** lors de chaque `INSERT`, `UPDATE` ou `DELETE` sur `LignesCommandes`
4. ✅ Les totaux sont **disponibles lors d'un SELECT direct** dans la base de données
5. ✅ Le code C# n'a plus besoin de calculer les totaux manuellement

---

## 📚 **Documentation Complémentaire**

- **TRIGGERS_SQL.md** : Documentation complète du trigger SQL
- **ANALYSE_CALCUL_CHAMPS.md** : Analyse comparative entre procédures stockées et calcul dans l'application

---

## 🆘 **Dépannage**

### **Problème : Le trigger ne se déclenche pas**

**Solution** :
1. Vérifier que le trigger existe : `SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`
2. Vérifier que le trigger n'est pas désactivé : `SELECT is_disabled FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`
3. Vérifier les logs SQL Server pour les erreurs

### **Problème : Les totaux ne sont pas à jour**

**Solution** :
1. Vérifier que le trigger se déclenche : Ajouter des logs dans le trigger
2. Vérifier que les données sont correctes dans `LignesCommandes`
3. Vérifier que les `CommandeId` sont corrects

### **Problème : Erreur lors de l'application de la migration**

**Solution** :
1. Vérifier que la base de données est accessible
2. Vérifier que les permissions sont correctes
3. Vérifier que le trigger n'existe pas déjà : `SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`

---

## 🎉 **Conclusion**

Les triggers SQL sont maintenant implémentés et les totaux de commande sont calculés automatiquement dans la base de données. Les champs sont persistés et disponibles lors d'un SELECT direct, ce qui répond à votre besoin initial.



## ✅ **Modifications Effectuées**

### **1. Modèle Commande** ✅
- **Fichier** : `src/DeclarationImportationService.Domain/Models/Commande.cs`
- **Changement** : Retiré `[DatabaseGenerated(DatabaseGeneratedOption.Computed)]` des champs :
  - `MasseBrute`
  - `MasseNette`
  - `ValeurDevise`
  - `ValeurFCFA`
  - `Volume`
- **Raison** : Ces champs sont maintenant calculés par les triggers SQL, mais **persistés** dans la base de données pour être disponibles lors d'un SELECT direct.

### **2. Code C#** ✅
- **Fichiers nettoyés** :
  - `CreateLigneCommandeCommandHandler.cs` : Retiré le code de calcul des totaux
  - `LigneService.cs` : Retiré les méthodes `RecalculateCommandeTotalsAsync` et `CalculateCommandeTotals`
  - `CommandeService.cs` : Retiré la méthode `CalculateCommandeTotals`
- **Raison** : Les totaux sont maintenant calculés automatiquement par les triggers SQL, pas besoin de calculer manuellement.

### **3. Migration EF Core** ✅
- **Fichier** : `src/DeclarationImportationService.Infrastructure/Migrations/20250125000000_AddTriggersForCommandeTotals.cs`
- **Contenu** : Création du trigger `trg_UpdateCommandeTotals` qui :
  - Se déclenche après `INSERT`, `UPDATE` ou `DELETE` sur `LignesCommandes`
  - Recalcule automatiquement les totaux de la commande associée
  - Met à jour les champs `MasseBrute`, `MasseNette`, `ValeurDevise`, `ValeurFCFA`, `Volume` dans la table `Commandes`

### **4. Documentation** ✅
- **Fichiers créés** :
  - `TRIGGERS_SQL.md` : Documentation complète du trigger SQL
  - `IMPLEMENTATION_TRIGGERS.md` : Ce fichier (guide d'implémentation)

---

## 🚀 **Application de la Migration**

### **Étape 1 : Appliquer la Migration**

```bash
# Naviguer vers le projet Infrastructure
cd D:\dev_netcore\microservice\DeclarationImportationService\src\DeclarationImportationService.Infrastructure

# Appliquer la migration
dotnet ef database update --context DossierDbContext
```

### **Étape 2 : Vérifier que le Trigger est Créé**

```sql
-- Vérifier que le trigger existe
SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';

-- Voir le code du trigger
SELECT OBJECT_DEFINITION(OBJECT_ID('trg_UpdateCommandeTotals'));
```

### **Étape 3 : Tester le Trigger**

```sql
-- Test 1 : INSERT
-- Insérer une ligne de commande
INSERT INTO LignesCommandes (ID, CommandeId, NoLigne, PositionTarifaire, Designation, Marque, Colisage, MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume, CreerLe, ModifierLe)
VALUES (NEWID(), 'COMMANDE_ID', 1, 123456, 'Produit Test', 'Marque Test', 'Colisage Test', 100.5, 90.5, 1000.00, 600000.00, 50.0, GETDATE(), GETDATE());

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';

-- Test 2 : UPDATE
-- Modifier une ligne de commande
UPDATE LignesCommandes
SET MasseBrute = 200.5, ValeurDevise = 2000.00
WHERE ID = 'LIGNE_ID';

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';

-- Test 3 : DELETE
-- Supprimer une ligne de commande
DELETE FROM LignesCommandes
WHERE ID = 'LIGNE_ID';

-- Vérifier que les totaux de la commande sont mis à jour
SELECT MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume
FROM Commandes
WHERE ID = 'COMMANDE_ID';
```

---

## 📋 **Vérification des Données**

### **Vérifier que les Totaux sont Corrects**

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

---

## ⚠️ **Points d'Attention**

### **1. ModelSnapshot EF Core**

Le `DossierDbContextModelSnapshot.cs` contient encore `ValueGeneratedOnAddOrUpdate()` pour les champs calculés. **C'est normal** car le snapshot reflète l'état avant la migration.

**Solution** : Lors de la prochaine migration générée par EF Core, le snapshot sera automatiquement mis à jour pour refléter que ces champs ne sont plus des colonnes calculées.

### **2. Migration Manuelle**

La migration `20250125000000_AddTriggersForCommandeTotals` a été créée **manuellement** car EF Core ne peut pas générer automatiquement les triggers SQL.

**Important** : Si vous devez créer une nouvelle migration après celle-ci, EF Core devrait détecter que les champs ne sont plus des colonnes calculées et mettre à jour le snapshot automatiquement.

### **3. Rollback de la Migration**

Pour rollback la migration :

```bash
# Rollback vers la migration précédente
dotnet ef database update 20250723195008_UpdateLigneCommandeFields --context DossierDbContext
```

Le trigger sera automatiquement supprimé lors du rollback grâce à la méthode `Down()` de la migration.

---

## 🔍 **Vérification Post-Migration**

### **1. Vérifier que le Trigger Existe**

```sql
SELECT 
    name,
    is_disabled,
    create_date,
    modify_date
FROM sys.triggers
WHERE name = 'trg_UpdateCommandeTotals';
```

### **2. Vérifier que les Champs sont Persistés**

```sql
-- Vérifier que les champs ne sont pas des colonnes calculées
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Commandes'
AND COLUMN_NAME IN ('MasseBrute', 'MasseNette', 'ValeurDevise', 'ValeurFCFA', 'Volume');
```

### **3. Tester avec l'Application**

```bash
# Démarrer l'application
dotnet run --project src/DeclarationImportationService.Api

# Tester l'API
# 1. Créer une commande
# 2. Ajouter une ligne de commande
# 3. Vérifier que les totaux sont calculés automatiquement
# 4. Modifier une ligne de commande
# 5. Vérifier que les totaux sont recalculés
# 6. Supprimer une ligne de commande
# 7. Vérifier que les totaux sont recalculés
```

---

## ✅ **Résultat Attendu**

Après l'application de la migration :

1. ✅ Le trigger `trg_UpdateCommandeTotals` est créé dans la base de données
2. ✅ Les champs `MasseBrute`, `MasseNette`, `ValeurDevise`, `ValeurFCFA`, `Volume` sont **persistés** dans la table `Commandes`
3. ✅ Les totaux sont **automatiquement calculés** lors de chaque `INSERT`, `UPDATE` ou `DELETE` sur `LignesCommandes`
4. ✅ Les totaux sont **disponibles lors d'un SELECT direct** dans la base de données
5. ✅ Le code C# n'a plus besoin de calculer les totaux manuellement

---

## 📚 **Documentation Complémentaire**

- **TRIGGERS_SQL.md** : Documentation complète du trigger SQL
- **ANALYSE_CALCUL_CHAMPS.md** : Analyse comparative entre procédures stockées et calcul dans l'application

---

## 🆘 **Dépannage**

### **Problème : Le trigger ne se déclenche pas**

**Solution** :
1. Vérifier que le trigger existe : `SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`
2. Vérifier que le trigger n'est pas désactivé : `SELECT is_disabled FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`
3. Vérifier les logs SQL Server pour les erreurs

### **Problème : Les totaux ne sont pas à jour**

**Solution** :
1. Vérifier que le trigger se déclenche : Ajouter des logs dans le trigger
2. Vérifier que les données sont correctes dans `LignesCommandes`
3. Vérifier que les `CommandeId` sont corrects

### **Problème : Erreur lors de l'application de la migration**

**Solution** :
1. Vérifier que la base de données est accessible
2. Vérifier que les permissions sont correctes
3. Vérifier que le trigger n'existe pas déjà : `SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`

---

## 🎉 **Conclusion**

Les triggers SQL sont maintenant implémentés et les totaux de commande sont calculés automatiquement dans la base de données. Les champs sont persistés et disponibles lors d'un SELECT direct, ce qui répond à votre besoin initial.




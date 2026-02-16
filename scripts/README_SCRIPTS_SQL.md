# 📋 Scripts SQL – DeclarationImportationService

---

## 🔄 Migrations et référentiel

### **`ApplyReferentielIdFirstAndAutoId.sql`** (appliquer PK Id + auto-incrémentation en base)
À exécuter **manuellement dans SSMS** (ou sqlcmd) sur la base **MS_DECLARATION** lorsque les tables référentiel sont encore avec **PK sur Code** et **Id NULL** (rien n’a changé après les migrations EF).

Le script :
1. Supprime les FK vers les tables référentiel.
2. Pour chaque table référentiel : remplit Id (NEWID si NULL), met Id en NOT NULL, supprime la PK sur Code, recrée la table avec **Id en première colonne** et **PK sur Id**, recrée un index unique sur Code, ajoute **DEFAULT NEWID()** sur Id.
3. Gère **Incoterms** (création de IncotermsModules, migration de ModuleId, suppression de la colonne ModuleId).
4. Normalise **BureauxDedouanements** en **BureauxDouanes** et la colonne **BureauDouane** dans Commandes.
5. Réajoute toutes les clés étrangères.

**Comment exécuter :** Ouvrir le fichier dans SQL Server Management Studio, se connecter à l’instance et sélectionner la base **MS_DECLARATION**, puis exécuter (F5). Le script est dans une transaction : en cas d’erreur, tout est annulé.

### **`FixUniteStatistiquesIdFirst.sql`** (UniteStatistiques uniquement)
À exécuter si **seule** la table **UniteStatistiques** doit avoir **Id en première colonne** (et PK sur Id, index unique sur Code, DEFAULT NEWID() sur Id). Utile si le script complet `ApplyReferentielIdFirstAndAutoId.sql` échoue (par ex. sur Incoterms) ou pour une correction ciblée. Exécuter dans SSMS sur la base **MS_DECLARATION**.

### **`SyncMigrationHistory.sql`**
À exécuter **si** la base a déjà les tables métier (Dossier, Commande, LignesCommande, Routiers, etc.) mais que `__EFMigrationsHistory` est vide ou incomplète.  
Après exécution, lancer : `dotnet ef database update` (seule la migration **AddReferentielTablesAndFk** sera appliquée).

### **`CreateReferentielTables.sql`** (créer les 23 tables référentiel)
À exécuter quand les tables **Pays**, **Departments**, **Devises**, **Ports**, **BureauxDedouanements**, **Incoterms**, **UniteStatistiques**, etc. sont **absentes**.  
Le script crée les 23 tables du référentiel avec `IF NOT EXISTS` (idempotent). Il ne modifie pas les tables existantes (Dossiers, Commandes, LignesCommandes, Aeriens, Fluvials, Maritimes, Routiers).

### **`CreateCoreTablesAndApplyReferentielFk.sql`** (rattrapage)
À exécuter **si** :
- Les tables **référentiel** existent déjà (créées par la migration AddReferentielTablesAndFk),
- Les tables **Dossier**, **Commande**, **LignesCommande**, **Aerien**, **Fluvial**, **Maritime**, **Routiers** n’existent pas (ou la migration a échoué à mi-chemin).

Le script :
1. Crée les tables noyau manquantes (Dossier, Commande, LignesCommande, Aerien, Fluvial, Maritime, Routiers).
2. Ajoute les index et clés étrangères vers le référentiel (Pays, Departments, Devises, etc.).
3. Marque la migration `20260131172924_AddReferentielTablesAndFk` comme appliquée dans `__EFMigrationsHistory`.

**Important :** Exécuter ce script sur la base **MS_DECLARATION** (ou celle utilisée par l’API), après une connexion sur la bonne base. Ne pas relancer `dotnet ef database update` après : la migration est déjà considérée comme appliquée.

---

## 📋 Scripts SQL pour les Triggers

## 🎯 **Objectif**

Ces scripts SQL permettent de :
1. ✅ Créer le trigger `trg_UpdateCommandeTotals`
2. ✅ Recalculer les totaux pour les commandes existantes
3. ✅ Vérifier que le trigger fonctionne correctement

## 📁 **Fichiers**

### **1. `CreateTriggerAndRecalculateTotals.sql`**
Script principal qui :
- Vérifie si le trigger existe
- Crée le trigger `trg_UpdateCommandeTotals`
- Recalcule les totaux pour toutes les commandes existantes
- Affiche les résultats

### **2. `VerifierTrigger.sql`**
Script de vérification qui :
- Vérifie si le trigger existe
- Affiche le code du trigger
- Vérifie les totaux des commandes
- Affiche la structure de la table `Commandes`

## 🚀 **Utilisation**

### **Étape 1 : Modifier le nom de la base de données**

Dans chaque script, remplacez `[VotreBaseDeDonnees]` par le nom de votre base de données :

```sql
USE [VotreBaseDeDonnees] -- Remplacez par le nom de votre base de données
```

**Exemple :**
```sql
USE [DeclarationImportationService] -- Ou le nom de votre base de données
```

### **Étape 2 : Exécuter le script principal**

1. Ouvrez **SQL Server Management Studio (SSMS)** ou une autre interface SQL
2. Connectez-vous à votre serveur SQL Server
3. Ouvrez le fichier `CreateTriggerAndRecalculateTotals.sql`
4. **Modifiez le nom de la base de données** (voir Étape 1)
5. Exécutez le script (F5 ou bouton "Execute")

### **Étape 3 : Vérifier les résultats**

1. Ouvrez le fichier `VerifierTrigger.sql`
2. **Modifiez le nom de la base de données** (voir Étape 1)
3. Exécutez le script (F5 ou bouton "Execute")
4. Vérifiez que :
   - Le trigger existe
   - Les totaux sont calculés
   - Les valeurs sont correctes

## ⚠️ **Important : Triggers vs Procédures Stockées**

### **Les triggers ne sont PAS dans les procédures stockées**

Les triggers SQL Server sont **différents** des procédures stockées :

- **Triggers** : Exécutés automatiquement lors d'opérations INSERT/UPDATE/DELETE
- **Procédures stockées** : Exécutées manuellement avec `EXEC NomProcedure`

### **Où trouver les triggers dans SSMS ?**

1. Dans **SQL Server Management Studio**, naviguez vers :
   - **Votre base de données** → **Tables** → **LignesCommandes** → **Triggers**
2. Vous devriez voir `trg_UpdateCommandeTotals` dans la liste des triggers

### **Vérifier les triggers avec SQL**

```sql
-- Vérifier tous les triggers
SELECT 
    name AS NomTrigger,
    is_disabled AS EstDesactive,
    create_date AS DateCreation,
    parent_class_desc AS TypeParent
FROM sys.triggers
WHERE parent_class_desc = 'OBJECT_OR_COLUMN';

-- Vérifier le trigger spécifique
SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';
```

## 🔍 **Vérification des Totaux**

### **Vérifier que les totaux sont calculés**

```sql
-- Afficher les commandes avec leurs totaux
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

### **Comparer les totaux calculés avec les sommes des lignes**

```sql
-- Vérifier que les totaux correspondent aux sommes des lignes
SELECT 
    c.ID,
    c.NoFacture,
    c.MasseBrute AS MasseBrute_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.MasseBrute, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS MasseBrute_Calcule,
    c.ValeurDevise AS ValeurDevise_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.ValeurDevise, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS ValeurDevise_Calcule
FROM Commandes c
WHERE EXISTS (SELECT 1 FROM LignesCommandes l WHERE l.CommandeId = c.ID);
```

## 🛠️ **Dépannage**

### **Problème : Le trigger n'existe pas**

**Solution :**
1. Vérifiez que le script `CreateTriggerAndRecalculateTotals.sql` a été exécuté
2. Vérifiez que le nom de la base de données est correct
3. Vérifiez les permissions (vous devez avoir les droits pour créer des triggers)

### **Problème : Les totaux sont NULL**

**Solution :**
1. Vérifiez que les commandes ont des lignes associées
2. Exécutez la partie "Recalculer les totaux" du script `CreateTriggerAndRecalculateTotals.sql`
3. Vérifiez que les lignes ont des valeurs non NULL pour les champs calculés

### **Problème : Les totaux ne sont pas à jour après INSERT/UPDATE/DELETE**

**Solution :**
1. Vérifiez que le trigger existe : `SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`
2. Vérifiez que le trigger n'est pas désactivé : `SELECT is_disabled FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`
3. Vérifiez les logs SQL Server pour les erreurs

### **Problème : Erreur lors de l'exécution du script**

**Solution :**
1. Vérifiez que le nom de la base de données est correct
2. Vérifiez que les tables `Commandes` et `LignesCommandes` existent
3. Vérifiez que les colonnes existent dans les tables
4. Vérifiez les permissions (vous devez avoir les droits pour créer des triggers et mettre à jour des tables)

## 📚 **Références**

- **TRIGGERS_SQL.md** : Documentation complète du trigger SQL
- **IMPLEMENTATION_TRIGGERS.md** : Guide d'implémentation

## ✅ **Checklist de Vérification**

- [ ] Le script `CreateTriggerAndRecalculateTotals.sql` a été exécuté
- [ ] Le trigger `trg_UpdateCommandeTotals` existe dans la base de données
- [ ] Les totaux des commandes existantes ont été recalculés
- [ ] Les totaux sont visibles lors d'un SELECT sur la table `Commandes`
- [ ] Les totaux sont mis à jour automatiquement lors d'INSERT/UPDATE/DELETE sur `LignesCommandes`
- [ ] Les valeurs des totaux correspondent aux sommes des lignes



## 🎯 **Objectif**

Ces scripts SQL permettent de :
1. ✅ Créer le trigger `trg_UpdateCommandeTotals`
2. ✅ Recalculer les totaux pour les commandes existantes
3. ✅ Vérifier que le trigger fonctionne correctement

## 📁 **Fichiers**

### **1. `CreateTriggerAndRecalculateTotals.sql`**
Script principal qui :
- Vérifie si le trigger existe
- Crée le trigger `trg_UpdateCommandeTotals`
- Recalcule les totaux pour toutes les commandes existantes
- Affiche les résultats

### **2. `VerifierTrigger.sql`**
Script de vérification qui :
- Vérifie si le trigger existe
- Affiche le code du trigger
- Vérifie les totaux des commandes
- Affiche la structure de la table `Commandes`

## 🚀 **Utilisation**

### **Étape 1 : Modifier le nom de la base de données**

Dans chaque script, remplacez `[VotreBaseDeDonnees]` par le nom de votre base de données :

```sql
USE [VotreBaseDeDonnees] -- Remplacez par le nom de votre base de données
```

**Exemple :**
```sql
USE [DeclarationImportationService] -- Ou le nom de votre base de données
```

### **Étape 2 : Exécuter le script principal**

1. Ouvrez **SQL Server Management Studio (SSMS)** ou une autre interface SQL
2. Connectez-vous à votre serveur SQL Server
3. Ouvrez le fichier `CreateTriggerAndRecalculateTotals.sql`
4. **Modifiez le nom de la base de données** (voir Étape 1)
5. Exécutez le script (F5 ou bouton "Execute")

### **Étape 3 : Vérifier les résultats**

1. Ouvrez le fichier `VerifierTrigger.sql`
2. **Modifiez le nom de la base de données** (voir Étape 1)
3. Exécutez le script (F5 ou bouton "Execute")
4. Vérifiez que :
   - Le trigger existe
   - Les totaux sont calculés
   - Les valeurs sont correctes

## ⚠️ **Important : Triggers vs Procédures Stockées**

### **Les triggers ne sont PAS dans les procédures stockées**

Les triggers SQL Server sont **différents** des procédures stockées :

- **Triggers** : Exécutés automatiquement lors d'opérations INSERT/UPDATE/DELETE
- **Procédures stockées** : Exécutées manuellement avec `EXEC NomProcedure`

### **Où trouver les triggers dans SSMS ?**

1. Dans **SQL Server Management Studio**, naviguez vers :
   - **Votre base de données** → **Tables** → **LignesCommandes** → **Triggers**
2. Vous devriez voir `trg_UpdateCommandeTotals` dans la liste des triggers

### **Vérifier les triggers avec SQL**

```sql
-- Vérifier tous les triggers
SELECT 
    name AS NomTrigger,
    is_disabled AS EstDesactive,
    create_date AS DateCreation,
    parent_class_desc AS TypeParent
FROM sys.triggers
WHERE parent_class_desc = 'OBJECT_OR_COLUMN';

-- Vérifier le trigger spécifique
SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';
```

## 🔍 **Vérification des Totaux**

### **Vérifier que les totaux sont calculés**

```sql
-- Afficher les commandes avec leurs totaux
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

### **Comparer les totaux calculés avec les sommes des lignes**

```sql
-- Vérifier que les totaux correspondent aux sommes des lignes
SELECT 
    c.ID,
    c.NoFacture,
    c.MasseBrute AS MasseBrute_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.MasseBrute, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS MasseBrute_Calcule,
    c.ValeurDevise AS ValeurDevise_Commande,
    (SELECT ISNULL(SUM(ISNULL(l.ValeurDevise, 0)), 0) FROM LignesCommandes l WHERE l.CommandeId = c.ID) AS ValeurDevise_Calcule
FROM Commandes c
WHERE EXISTS (SELECT 1 FROM LignesCommandes l WHERE l.CommandeId = c.ID);
```

## 🛠️ **Dépannage**

### **Problème : Le trigger n'existe pas**

**Solution :**
1. Vérifiez que le script `CreateTriggerAndRecalculateTotals.sql` a été exécuté
2. Vérifiez que le nom de la base de données est correct
3. Vérifiez les permissions (vous devez avoir les droits pour créer des triggers)

### **Problème : Les totaux sont NULL**

**Solution :**
1. Vérifiez que les commandes ont des lignes associées
2. Exécutez la partie "Recalculer les totaux" du script `CreateTriggerAndRecalculateTotals.sql`
3. Vérifiez que les lignes ont des valeurs non NULL pour les champs calculés

### **Problème : Les totaux ne sont pas à jour après INSERT/UPDATE/DELETE**

**Solution :**
1. Vérifiez que le trigger existe : `SELECT * FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`
2. Vérifiez que le trigger n'est pas désactivé : `SELECT is_disabled FROM sys.triggers WHERE name = 'trg_UpdateCommandeTotals';`
3. Vérifiez les logs SQL Server pour les erreurs

### **Problème : Erreur lors de l'exécution du script**

**Solution :**
1. Vérifiez que le nom de la base de données est correct
2. Vérifiez que les tables `Commandes` et `LignesCommandes` existent
3. Vérifiez que les colonnes existent dans les tables
4. Vérifiez les permissions (vous devez avoir les droits pour créer des triggers et mettre à jour des tables)

## 📚 **Références**

- **TRIGGERS_SQL.md** : Documentation complète du trigger SQL
- **IMPLEMENTATION_TRIGGERS.md** : Guide d'implémentation

## ✅ **Checklist de Vérification**

- [ ] Le script `CreateTriggerAndRecalculateTotals.sql` a été exécuté
- [ ] Le trigger `trg_UpdateCommandeTotals` existe dans la base de données
- [ ] Les totaux des commandes existantes ont été recalculés
- [ ] Les totaux sont visibles lors d'un SELECT sur la table `Commandes`
- [ ] Les totaux sont mis à jour automatiquement lors d'INSERT/UPDATE/DELETE sur `LignesCommandes`
- [ ] Les valeurs des totaux correspondent aux sommes des lignes




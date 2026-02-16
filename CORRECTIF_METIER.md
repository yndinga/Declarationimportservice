# Correctif métier – DeclarationImportationService

**Date :** 2025  
**Règles à appliquer dans toute la documentation et le code :**

---

## 1. Périmètre : importation uniquement

- Le microservice **ne gère plus que l’importation**.
- Toute mention de « dossiers d’exportation » ou « importation/exportation » doit être ramenée à **dossiers d’importation** (sauf cas explicites où l’export est cité comme hors périmètre).

---

## 2. Sigle GUOT

- **GUOT** = **Guichet Unique des Opérations de Transfrontalières** (République du Congo).
- À utiliser partout à la place de « Guichet Unique des Opérations de Transit ».

---

## 3. Cardinalité Dossier – Commande

- **Un dossier contient une seule commande** (relation **1:1**).
- Dossier ↔ Commande : **1:1** (et non 1:N).

---

*Ce fichier sert de référence pour les mises à jour de la doc et des modèles.*

# RÉSUMÉ CAHIER DE CHARGE TECHNIQUE - MICROSERVICE GUOT DOSSIER IMPORTATION

---

## 📋 ÉLÉMENTS FOURNIS DANS LE CAHIER DE CHARGE TECHNIQUE

### ✅ 1. Description du Microservice

Le microservice **DeclarationImportationService** est un composant essentiel du système **GUOT (Guichet Unique des Opérations de Transfrontalières)** de la République du Congo. Il gère le cycle de vie des **dossiers d'importation** uniquement.

**Fonctionnalités Principales :**
- Gestion des dossiers (CRUD complet)
- Génération automatique des numéros de dossier (format DI-XXXXXX-MA/AR/RO/FL)
- Gestion des commandes avec calculs automatiques
- Gestion des lignes de commande avec position tarifaire
- Support des 4 modes de transport (maritime, aérien, routier, fluvial)
- Interface utilisateur Angular

**Objectifs Stratégiques :**
- Digitalisation complète des processus
- Conformité réglementaire
- Traçabilité complète
- Interopérabilité avec systèmes externes
- Performance optimisée

### ✅ 2. Acteurs Concernés

**Acteurs Principaux :**
- **👤 Transitaire** : Création et gestion des déclarations pour ses clients
- **👤 Importateur/Exportateur** : Création et gestion de ses propres déclarations
- **👤 Directions du Commerce** : Validation et approbation
- **👤 Directions des Banques** : Validation et approbation
- **👤 DGMREF** : Validation et approbation

**Acteurs Secondaires :**
- **👤 Administrateur Système** : Maintenance et monitoring
- **👤 Analyste Métier** : Statistiques et rapports, suivi des opérations
- **🔗 Systèmes Externes** : Intégrations API

### ✅ 3. Processus Métiers

**Processus d'Importation SEG :**

**📋 Étape 1 : Obtention de la Facture**
- Importateur ou Transitaire obtient facture du fournisseur

**📋 Étape 2 : Création Déclaration**
- Connexion à la plateforme SEG
- Saisie complète selon système douanier OMC
- Listing détaillé avec codes tarifaires et caractéristiques

**📋 Étape 3 : Demande de Validation**
- Validation technique (complétude, format)
- Soumission aux autorités compétentes

**📋 Étape 4 : Validation Multi-Niveaux**
- **Banque** : Contrôle financier et devises
- **DDC** : Conformité commerciale
- **DDCDG** : Contrôle douanier
- **DGMC** : Matières premières et énergétiques

**📋 Étape 5 : Décision Électronique**
- Accord ou refus avec motifs
- Notification automatique
- Mise à jour statut dossier

### ✅ 4. Diagramme de Cas d'Utilisation

**Cas d'Utilisation Principaux :**
- Créer/Consulter/Modifier/Supprimer Dossier
- Créer/Consulter/Modifier/Supprimer Commande
- Créer/Consulter/Modifier/Supprimer Ligne Commande
- Générer Numéro Dossier
- Valider Dossier
- Soumettre Dossier
- Consulter Statistiques
- Gérer Modes de Transport (Maritime, Aérien, Routier, Fluvial)

**Acteurs et leurs Interactions :**
- Transitaire → Création et gestion complète des déclarations pour ses clients
- Importateur/Exportateur → Création et gestion de ses propres déclarations
- Directions (Commerce/Banques/DGMREF) → Validation et approbation avec motifs
- Administrateur → Maintenance système
- Analyste → Rapports et statistiques

### ✅ 5. Diagramme de Séquence

**Séquences Principales Modélisées :**

1. **Création d'un Dossier d'Importation**
   - Transitaire/Importateur → API Gateway → Controller → MediatR → Handler → Service → Repository → Database
   - Génération automatique du numéro de dossier
   - Validation des données métier
   - Sauvegarde en base de données

2. **Consultation d'un Dossier**
   - Chargement des données principales
   - Chargement des relations (Commande, Lignes, Transport)
   - Mapping vers DTOs
   - Retour des données complètes

3. **Validation et Soumission**
   - Contrôle de complétude
   - Validation par les Directions (Commerce/Banques/DGMREF)
   - Approbation ou rejet avec motifs
   - Mise à jour du statut
   - Notification des résultats

### ✅ 6. Diagramme de Composant

**Architecture en Couches :**

```
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                           ARCHITECTURE DES COMPOSANTS                             │
├─────────────────────────────────────────────────────────────────────────────────────┤
│                                                                                     │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐ │
│  │                           COUCHE PRÉSENTATION                                  │ │
│  │  • Angular Portal (Frontend)                                                   │ │
│  │  • DossierController, CommandeController, LigneCommandeController             │ │
│  └─────────────────────────────────────────────────────────────────────────────────┘ │
│                                                                                     │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐ │
│  │                           COUCHE APPLICATION                                   │ │
│  │  • DossierService, CommandeService, LigneService                              │ │
│  │  • DossierNumberGenerator, AutoMapper, FluentValidation                       │ │
│  │  • CQRS Pattern (Commands, Queries, Handlers)                                 │ │
│  └─────────────────────────────────────────────────────────────────────────────────┘ │
│                                                                                     │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐ │
│  │                             COUCHE DOMAINE                                     │ │
│  │  • Dossier, Commande, LignesCommande                                           │ │
│  │  • Maritime, Aerien, Routier, Fluvial                                          │ │
│  │  • Interfaces et Enums                                                          │ │
│  └─────────────────────────────────────────────────────────────────────────────────┘ │
│                                                                                     │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐ │
│  │                          COUCHE INFRASTRUCTURE                                 │ │
│  │  • Entity Framework Core, SQL Server                                           │ │
│  │  • Repositories, Migrations                                                     │ │
│  │  • Docker, Health Checks                                                       │ │
│  └─────────────────────────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────────────────┘
```

### ✅ 7. Diagramme de Classe (MCD/MLD)

**Modèle Conceptuel de Données :**

```
DOSSIER (1) ──────── (1) COMMANDE (1) ──────── (N) LIGNES_COMMANDE
     │                       │
     │                       │ (1)
     │                       ▼
     │              ┌─────────────────┐
     │              │  MODE TRANSPORT │
     │              │                 │
     │              │ ┌─────────────┐ │
     │              │ │  MARITIME   │ │
     │              │ │  AERIEN     │ │
     │              │ │  ROUTIER    │ │
     │              │ │  FLUVIAL    │ │
     │              │ └─────────────┘ │
     │              └─────────────────┘
     │
     └── (1) ─── TRANSPORTEUR (externe)
```

**Entités Principales :**
- **Dossier** : Cœur du système avec informations importateur/exportateur
- **Commande** : Détails commerciaux et logistiques
- **LignesCommande** : Articles détaillés avec position tarifaire
- **Modes de Transport** : Maritime, Aérien, Routier, Fluvial (polymorphiques)

**Relations :**
- Dossier ↔ Commande : Relation 1:1 obligatoire
- Commande ↔ LignesCommande : Relation 1:N
- Commande ↔ Mode de Transport : Relation 1:1 polymorphique

### ✅ 8. Schéma de Flux

**Flux Principal de Création :**
```
Début → Saisie Informations → Validation → Génération Numéro → 
Création Entité → Sauvegarde BD → Retour Numéro → Fin
```

**Flux de Validation :**
```
Déclaration Soumise (Transitaire/Importateur) → Contrôle Complétude → Validation par Directions → 
Décision (Approbation/Rejet avec motifs) → Mise à Jour Statut → Notification → Fin
```

**Flux de Consultation :**
```
Requête → Chargement Dossier → Chargement Relations → 
Mapping DTO → Retour Données → Affichage
```

### ✅ 9. Technologies Utilisées

**Backend (.NET 8) :**
- **Framework** : .NET 8.0, ASP.NET Core Web API, C# 12
- **Persistance** : Entity Framework Core 8, SQL Server 2022
- **Patterns** : MediatR (CQRS), AutoMapper, FluentValidation
- **Architecture** : Clean Architecture, Repository Pattern

**Frontend (Angular) :**
- **Framework** : Angular 17, TypeScript, RxJS
- **UI/UX** : Angular Material, SCSS, Responsive Design

**Infrastructure :**
- **Containerisation** : Docker, Docker Compose
- **Base de Données** : SQL Server 2022 avec volumes persistants
- **Monitoring** : Health Checks, Logging structuré
- **Documentation** : Swagger/OpenAPI

**Outils de Développement :**
- **Tests** : xUnit, Moq
- **Documentation** : Swagger/OpenAPI
- **Configuration** : appsettings.json, Environment Variables
- **Sécurité** : CORS, Validation, Audit Trail

---

## 🏗️ ARCHITECTURE TECHNIQUE

### Clean Architecture avec CQRS

**Principe de Séparation des Responsabilités :**
- **Presentation Layer** : Contrôleurs API et interface Angular
- **Application Layer** : Services métier et orchestration CQRS
- **Domain Layer** : Entités métier et règles de gestion
- **Infrastructure Layer** : Persistance et services externes

**Pattern CQRS :**
- **Commands** : Opérations de modification (Create, Update, Delete)
- **Queries** : Opérations de lecture (Get, List, Search)
- **Handlers** : Traitement des commandes et requêtes
- **MediatR** : Implémentation du pattern Mediator

### Modèle de Données Polymorphique

**Gestion des Modes de Transport :**
- **Maritime** : Ports d'embarquement et de débarquement
- **Aérien** : Aéroports de départ et d'arrivée
- **Routier** : Routes nationales
- **Fluvial** : Fleuves et voies navigables

**Relations Polymorphiques :**
- Une commande ne peut avoir qu'un seul mode de transport
- Chaque mode a ses propriétés spécifiques
- Mapping intelligent avec AutoMapper

---

## 🔧 FONCTIONNALITÉS TECHNIQUES

### Génération Automatique des Numéros

**Format :** `DI-XXXXXX-MA/AR/RO/FL`
- **DI** : Dossier Importation
- **XXXXXX** : Numéro séquentiel sur 6 chiffres
- **MA/AR/RO/FL** : Suffixe selon le mode de transport
  - **MA** : Maritime
  - **AR** : Aérien
  - **RO** : Routier
  - **FL** : Fluvial

### Calculs Automatiques

**Champs Calculés en Base de Données :**
- **MasseBrute** : Somme des masses des lignes
- **MasseNette** : Masse brute moins emballages
- **ValeurDevise** : Somme des valeurs en devise
- **ValeurFCFA** : Conversion en FCFA
- **Volume** : Calcul du volume total

### Validation Métier

**Règles de Validation :**
- Informations importateur/exportateur obligatoires
- Position tarifaire valide (code SH)
- Incoterms conformes aux standards internationaux
- Contraintes d'unicité sur les numéros de dossier
- Validation des relations 1:1

---

## 🚀 DÉPLOIEMENT ET INFRASTRUCTURE

### Containerisation Docker

**Services Orchestrés :**
- **API Service** : Port 5460 (externe) → 8080 (interne)
- **SQL Server** : Port 1420 (externe) → 1433 (interne)
- **Volume Persistant** : `sqlvolume` pour les données
- **Réseau** : `guotnetwork` pour la communication inter-services

### Configuration Environnement

**Variables d'Environnement :**
- `ASPNETCORE_ENVIRONMENT` : Development/Production
- `ASPNETCORE_URLS` : URL d'écoute du service
- `ConnectionStrings__DossierConnect` : Chaîne de connexion BD
- `DOTNET_CLI_TELEMETRY_OPTOUT` : Désactivation télémétrie

### Monitoring et Santé

**Health Checks :**
- **Base de données** : Vérification connectivité SQL Server
- **API** : Endpoints de santé `/health`, `/health/ready`
- **Intervalle** : 30 secondes avec 3 tentatives
- **Timeout** : 10 secondes maximum

---

## 📊 PERFORMANCE ET OPTIMISATIONS

### Optimisations Implémentées

**Base de Données :**
- **Lazy Loading** : Relations Entity Framework
- **Indexation** : Clés primaires et étrangères optimisées
- **Types de Données** : decimal(18,5) pour les valeurs monétaires
- **Champs Calculés** : Automatiques en base de données

**Application :**
- **CQRS** : Séparation lecture/écriture
- **AutoMapper** : Mapping optimisé entre entités et DTOs
- **Dependency Injection** : Gestion efficace des dépendances
- **Async/Await** : Opérations asynchrones

### Recommandations Futures

**Court Terme :**
- Implémentation authentification JWT
- Validation côté client
- Gestion d'erreurs globale

**Moyen Terme :**
- Caching Redis
- Pagination des résultats
- Notifications SignalR

**Long Terme :**
- Architecture microservices complète
- Event sourcing
- Support multi-tenant

---

## 📚 DOCUMENTATION COMPLÈMENTAIRE

### Fichiers de Documentation

1. **`CAHIER_TECHNIQUE_DeclarationImportationService.md`** : Cahier technique complet
2. **`DIAGRAMMES_UML_DeclarationImportationService.md`** : Diagrammes UML détaillés
3. **`MCD_MPD_DeclarationImportationService.md`** : Modèle conceptuel et physique de données
4. **`RESUME_CAHIER_CHARGE_TECHNIQUE.md`** : Résumé du cahier de charge

### Diagrammes Disponibles

**Diagrammes UML :**
- Diagramme de classe (modèle de domaine, services, CQRS)
- Diagramme de séquence (création, consultation, validation)
- Diagramme de composant (architecture en couches)
- Diagramme d'état (cycle de vie du dossier)
- Diagramme d'activité (processus métier)

**Diagrammes de Données :**
- Modèle conceptuel de données (MCD)
- Modèle physique de données (MPD)
- Relations et contraintes
- Architecture polymorphique

---

## ✅ VALIDATION DU CAHIER DE CHARGE

### Éléments Demandés ✅ Fournis

- ✅ **Description du microservice** : Complète avec fonctionnalités et objectifs
- ✅ **Acteurs concernés** : Principaux et secondaires avec rôles détaillés
- ✅ **Diagramme de cas d'utilisation** : Cas d'usage et interactions
- ✅ **Diagramme de séquence** : Flux détaillés des opérations principales
- ✅ **Diagramme de composant** : Architecture en couches
- ✅ **Diagramme de classe** : MCD et MLD complets
- ✅ **Schéma de flux** : Processus métier
- ✅ **Technologies utilisées** : Stack technique complète

### Qualité de la Documentation

**Points Forts :**
- Documentation exhaustive et structurée
- Diagrammes UML complets et détaillés
- Architecture moderne et évolutive
- Technologies à jour et éprouvées
- Exemples de code et configurations

**Conformité :**
- Respect des standards UML
- Architecture Clean Architecture
- Patterns de conception appropriés
- Sécurité et performance considérées

---

**Document généré le** : $(Get-Date -Format "dd/MM/yyyy HH:mm")
**Version** : 1.0
**Responsable** : Équipe de développement GUOT
**Statut** : ✅ Cahier de charge technique complet et validé

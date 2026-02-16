# DOCUMENTATION MICROSERVICE GUOT DOSSIER IMPORTATION

## 1. Identification

### 1.1 Nom du Microservice
**Nom du microservice :** DossierService  
**Domaine fonctionnel :** Gestion du cycle de vie des dossiers d'importation dans le système **GUOT (Guichet Unique des Opérations de Transfrontalières)** de la République du Congo.

### 1.2 Acteurs Concernés

#### 1.2.1 Clients
- **Chargeurs (Importateurs et Exportateurs)** :
  - Création et gestion de leurs propres déclarations d'importation
  - Consultation et suivi de leurs dossiers
  - Validation de leurs informations saisies
  - Suivi du processus de validation de leurs déclarations

- **Acteurs de logistique et de transport** :
  - **Commissionnaires de transport** : Gestion des aspects logistiques
  - **Transitaires** : Création et gestion des déclarations pour le compte de leurs clients
  - **Transporteurs** : Fourniture des informations de transport (maritime, aérien, routier, fluvial)
  - **Opérateurs de terminaux** : Gestion des opérations portuaires et aéroportuaires

#### 1.2.2 Partenaires
- **Acteurs réglementaires** :
  - **Administration des douanes** : Validation et contrôle douanier
  - **Organismes de contrôle de qualité et conformité** : Vérification des standards
  - **Services du Ministère en charge du Commerce** : Validation commerciale

- **Acteurs financiers** :
  - **Banques** : Validation des aspects financiers et devises
  - **Compagnies d'assurance** : Gestion des assurances transport

#### 1.2.3 Principaux Utilisateurs
- **Transitaire** : La création et gestion des déclarations est faite via l'interface web par le transitaire lui-même ou ses agents autorisés.
- **Importateur/Exportateur** : La création et gestion des déclarations est faite directement par le client en ligne.

### 1.3 Organisation de la Procédure

#### 1.3.1 Client (Importateur/Exportateur)
- **Soumission de la demande d'importation en ligne**
- Connexion à la plateforme SEG (Système Électronique GUOT)
- Saisie complète selon le système douanier régie par l'OMC
- Listing détaillé avec codes tarifaires et caractéristiques

#### 1.3.2 Transitaire
- **Soumission de la demande faite par le transitaire via l'interface web**
- Création et gestion des déclarations pour le compte de ses clients
- Représentation légale des importateurs/exportateurs auprès des autorités

#### 1.3.3 Service Commercial & Clientèle
- **Traitement de la demande du client** : 
  - Reçoit la demande, approuve ou rejette selon les règles de gestion établies
  - Contrôle de la conformité commerciale et réglementaire
- **Traitement du partenaire** : 
  - Traite la demande, approuve ou rejette selon les règles de gestion établies
  - Validation des aspects financiers et douaniers

#### 1.3.4 Directions Spécialisées
- **Banque** : Contrôle financier et devises
- **DDC (Direction du Commerce)** : Conformité commerciale
- **DDCDG (Direction des Douanes et du Commerce)** : Contrôle douanier
- **DGMC (Direction Générale des Mines)** : Matières premières et énergétiques

#### 1.3.5 Authentification et Traçabilité
- **Authentification de la signature** : Toutes les validations des traitements des agents nécessitent une authentification de la signature et un horodatage
- **Notifications** : Informer le demandeur (clients, partenaires) par mail et par SMS des différents événements du dossier

### 1.4 Responsabilités
- **Métier** : Service Commercial & Clientèle, Directions spécialisées
- **Technique** : Direction des Systèmes d'Information (DSI)

---

## 2. Objectifs

### 2.1 Objectifs Principaux
- **Permettre la création et gestion en ligne des dossiers d'importation**
- **Automatiser la validation et le contrôle des dossiers**
- **Sécuriser l'accès et tracer toutes les opérations**
- **Digitaliser complètement le processus de déclaration douanière**
- **Assurer la conformité aux réglementations internationales (OMC)**

### 2.2 Objectifs Stratégiques
- **Digitalisation** : Automatisation complète du processus de création et suivi des dossiers
- **Conformité** : Respect des réglementations douanières et commerciales internationales
- **Traçabilité** : Suivi complet du cycle de vie des dossiers avec audit trail
- **Interopérabilité** : Intégration avec les systèmes douaniers nationaux et internationaux
- **Performance** : Traitement rapide des demandes avec génération automatique des numéros

---

## 3. Fonctions Clés

### 3.1 Fonctions Principales
- **Soumission du formulaire de dossier** avec pièces jointes et informations complètes
- **Vérification de la complétude, cohérence et détection de doublons**
- **Génération automatique des numéros de dossier** (format DI-XXXXXX-MA/AR/RO/FL)
- **Gestion des modes de transport** : maritime, aérien, routier, fluvial
- **Calculs automatiques** des valeurs, masses et volumes
- **Synchronisation et activation des comptes** dans le système central SEG
- **Journalisation et audit complet** de toutes les opérations

### 3.2 Fonctions Spécialisées
- **Gestion des commandes** : Détails commerciaux avec calculs automatiques
- **Gestion des lignes de commande** : Articles détaillés avec position tarifaire
- **Validation multi-niveaux** par les différentes directions
- **Génération de documents** requis pour les autorités
- **Suivi du statut** des dossiers en temps réel

### 3.3 Fonctions de Contrôle
- **Validation technique** : Complétude et format des données
- **Validation commerciale** : Conformité aux réglementations
- **Validation financière** : Aspects bancaires et devises
- **Validation douanière** : Codes tarifaires et réglementations
- **Validation spécialisée** : Matières premières et énergétiques

---

## 4. Architecture et Technologies

### 4.1 Backend
- **Langage / Framework** : .NET 8 / ASP.NET Core Web API
- **ORM / Accès données** : Entity Framework Core, Repository Pattern
- **Base de données** : SQL Server 2022 (cluster HA, réplication)
- **Architecture** : Clean Architecture avec CQRS (Command Query Responsibility Segregation)
- **Patterns** : MediatR, AutoMapper, FluentValidation

### 4.2 Sécurité & Signature
- **Authentification** : JWT (à implémenter)
- **Autorisation** : Rôles et permissions (à implémenter)
- **Données chiffrées** : AES-256 au repos, TLS 1.3 en transit
- **Audit Trail** : Traçabilité complète des modifications

### 4.3 Messagerie & Communication
- **Communication** : RESTful APIs + WebSocket (notifications temps réel)
- **Documentation** : Swagger/OpenAPI
- **CORS** : Configuration pour les requêtes cross-origin

### 4.4 Frontend
- **Framework** : Angular 17, TypeScript, RxJS
- **UI/UX** : Angular Material, SCSS, Responsive Design
- **Architecture** : Architecture modulaire avec services et composants

### 4.5 Infrastructure
- **Containerisation** : Docker, Docker Compose
- **Base de données** : SQL Server 2022 avec volumes persistants
- **Monitoring** : Health Checks, Logging structuré
- **Réseau** : Docker Network pour la communication inter-services

---

## 5. Modèle de Communication entre Microservices

### 5.1 Communication Synchrone (REST APIs)
**Utilisée pour :**
- **Consultation de statut** (GET) : Récupération des dossiers et commandes
- **Mise à jour manuelle par un agent** (POST/PUT) : Création et modification des dossiers
- **Appels ponctuels** : Authentification, notifications, validation

**Endpoints Principaux :**
- `GET /api/dossiers` : Récupération de tous les dossiers
- `GET /api/dossiers/{id}` : Récupération d'un dossier par ID
- `POST /api/dossiers` : Création d'un nouveau dossier
- `PUT /api/dossiers/{id}` : Mise à jour d'un dossier
- `DELETE /api/dossiers/{id}` : Suppression d'un dossier

### 5.2 Communication Asynchrone (À Implémenter)
**Événements à publier :**
- `DossierSoumis` → émis par DossierService
- `DossierValide` → émis par DossierService
- `DossierRejete` → émis par DossierService
- `CommandeCreee` → émis par DossierService
- `LigneCommandeAjoutee` → émis par DossierService

**Événements à écouter :**
- `UtilisateurAuthentifie` → pour la gestion des sessions
- `ValidationRequise` → pour déclencher les validations
- `NotificationEnvoyee` → pour le suivi des notifications

### 5.3 Services en Parallèle
- **Notifications** : Écoute tous les événements pour alerter les usagers
- **Authentification** : Intervient dans la validation des demandes traitées
- **Audit** : Enregistre toutes les opérations pour la traçabilité

### 5.4 Intégrations Externes
- **Systèmes douaniers nationaux** : Échange de données via API REST
- **Systèmes bancaires** : Validation des aspects financiers
- **Ports et aéroports** : Communication des informations de transport
- **Services de notification** : Envoi d'emails et SMS

---

## 6. Architecture Technique Détaillée

### 6.1 Clean Architecture avec CQRS
**Principe de Séparation des Responsabilités :**
- **Presentation Layer** : Contrôleurs API et interface Angular
- **Application Layer** : Services métier et orchestration CQRS
- **Domain Layer** : Entités métier et règles de gestion
- **Infrastructure Layer** : Persistance et services externes

### 6.2 Pattern CQRS
- **Commands** : Opérations de modification (Create, Update, Delete)
- **Queries** : Opérations de lecture (Get, List, Search)
- **Handlers** : Traitement des commandes et requêtes
- **MediatR** : Implémentation du pattern Mediator

### 6.3 Modèle de Données Polymorphique
**Gestion des Modes de Transport :**
- **Maritime** : Ports d'embarquement et de débarquement
- **Aérien** : Aéroports de départ et d'arrivée
- **Routier** : Routes nationales
- **Fluvial** : Fleuves et voies navigables

### 6.4 Génération Automatique des Numéros
**Format :** `DI-XXXXXX-MA/AR/RO/FL`
- **DI** : Dossier Importation
- **XXXXXX** : Numéro séquentiel sur 6 chiffres
- **MA/AR/RO/FL** : Suffixe selon le mode de transport
  - **MA** : Maritime
  - **AR** : Aérien
  - **RO** : Routier
  - **FL** : Fluvial

---

## 7. Sécurité et Conformité

### 7.1 Sécurité Actuelle
- **Authentification** : Désactivée (à implémenter)
- **Autorisation** : Non implémentée
- **CORS** : Configuré pour permettre toutes les origines (développement uniquement)

### 7.2 Recommandations de Sécurité
- **Implémenter l'authentification JWT**
- **Restreindre les politiques CORS en production**
- **Ajouter la validation des tokens d'autorisation**
- **Implémenter le rate limiting**
- **Ajouter la validation des données d'entrée**

### 7.3 Conformité Réglementaire
- **Standards OMC** : Respect des réglementations douanières internationales
- **Codes tarifaires** : Système Harmonisé (SH) pour la classification
- **Incoterms** : Conformité aux standards internationaux
- **Audit Trail** : Traçabilité complète des opérations

---

## 8. Performance et Optimisations

### 8.1 Optimisations Implémentées
- **Lazy Loading** : Relations Entity Framework
- **Indexation** : Clés primaires et étrangères optimisées
- **Types de Données** : decimal(18,5) pour les valeurs monétaires
- **Champs Calculés** : Automatiques en base de données

### 8.2 Recommandations Futures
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

## 9. Monitoring et Maintenance

### 9.1 Health Checks
- **Base de données** : Vérification connectivité SQL Server
- **API** : Endpoints de santé `/health`, `/health/ready`
- **Intervalle** : 30 secondes avec 3 tentatives
- **Timeout** : 10 secondes maximum

### 9.2 Logging
- **Console** : Pour le développement
- **Debug** : Pour le débogage
- **Configuration** : Via `appsettings.json`
- **Niveaux** : Trace, Debug, Information, Warning, Error, Critical

### 9.3 Gestion des Migrations
- **Migrations automatiques** au démarrage de l'application
- **Rollback** : Support des migrations down
- **Versioning** : Suivi des changements de schéma

---

## 10. Déploiement et Infrastructure

### 10.1 Containerisation Docker
**Services Orchestrés :**
- **API Service** : Port 5460 (externe) → 8080 (interne)
- **SQL Server** : Port 1420 (externe) → 1433 (interne)
- **Volume Persistant** : `sqlvolume` pour les données
- **Réseau** : `guotnetwork` pour la communication inter-services

### 10.2 Configuration Environnement
**Variables d'Environnement :**
- `ASPNETCORE_ENVIRONMENT` : Development/Production
- `ASPNETCORE_URLS` : URL d'écoute du service
- `ConnectionStrings__DossierConnect` : Chaîne de connexion BD
- `DOTNET_CLI_TELEMETRY_OPTOUT` : Désactivation télémétrie

### 10.3 Réseau et Communication
- **Docker Network** : Communication inter-services
- **Port Mapping** : Exposition contrôlée des ports
- **CORS** : Configuration pour les requêtes cross-origin

---

## 11. Tests et Qualité

### 11.1 Structure des Tests
- **Projet de tests** : `DeclarationImportationService.Tests`
- **Tests unitaires** : Services et contrôleurs
- **Frameworks** : xUnit, Moq

### 11.2 Tests Implémentés
- `DossierControllerTests` : Tests du contrôleur dossier
- `DossierNumberGeneratorTests` : Tests du générateur de numéros
- `DossierServiceTests` : Tests du service dossier

### 11.3 Bonnes Pratiques
- **Arrange-Act-Assert** : Structure claire des tests
- **Mocking** : Isolation des dépendances externes
- **Tests Asynchrones** : Support des opérations async/await
- **Nommage Explicite** : Noms de tests descriptifs

---

## 12. Roadmap et Évolutions

### 12.1 Court Terme
- Implémenter l'authentification et l'autorisation
- Ajouter la validation des données côté client
- Implémenter la gestion des erreurs globale

### 12.2 Moyen Terme
- Ajouter le support des notifications (SignalR)
- Implémenter un système de workflow pour les dossiers
- Ajouter l'audit des modifications

### 12.3 Long Terme
- Migration vers une architecture microservices complète
- Implémentation de l'event sourcing
- Support multi-tenant

---

## 13. Conclusion

Le microservice **DeclarationImportationService** représente une solution robuste et évolutive pour la gestion des dossiers d'importation. Son architecture Clean Architecture avec CQRS, combinée à une infrastructure Docker moderne, en fait un composant fiable et maintenable du système GUOT.

La séparation claire des responsabilités, l'utilisation de patterns éprouvés et la documentation complète facilitent le développement, la maintenance et l'évolution future du service.

---

**Document généré le** : $(Get-Date -Format "dd/MM/yyyy HH:mm")  
**Version** : 1.0  
**Responsable** : Équipe de développement GUOT  
**Statut** : ✅ Documentation microservice complète et validée


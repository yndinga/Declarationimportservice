# CAHIER TECHNIQUE - MICROSERVICE GUOT DOSSIER IMPORTATION

## 1. PRÉSENTATION GÉNÉRALE

### 1.1 Description du Microservice

Le microservice **DeclarationImportationService** est un composant central du système **GUOT (Guichet Unique des Opérations de Transfrontalières)** de la République du Congo. Il gère le cycle de vie des **dossiers d'importation** uniquement, depuis leur création jusqu'à leur finalisation.

**Fonctionnalités Principales :**
- **Gestion des dossiers** : Création, modification, consultation et suppression des dossiers d'importation
- **Génération automatique** des numéros de dossier selon le format DI-XXXXXX-MA/AR/RO/FL
- **Gestion des commandes** : Détails commerciaux, calculs automatiques des valeurs et masses
- **Gestion des lignes de commande** : Articles détaillés avec position tarifaire
- **Modes de transport** : Support maritime, aérien, routier et fluvial
- **Interface utilisateur** : Portail web Angular pour la saisie et consultation

**Objectifs Stratégiques :**
- **Digitalisation** : Automatisation complète du processus de création et suivi des dossiers
- **Conformité** : Respect des réglementations douanières et commerciales internationales
- **Traçabilité** : Suivi complet du cycle de vie des dossiers avec audit trail
- **Interopérabilité** : Intégration avec les systèmes douaniers nationaux et internationaux
- **Performance** : Traitement rapide des demandes avec génération automatique des numéros

### 1.2 Acteurs Concernés

#### 1.2.1 Distinction des Rôles

**🔍 Différence Clé entre Transitaire et Importateur/Exportateur :**

- **Transitaire** : Professionnel qui effectue les déclarations **pour le compte d'autrui** (ses clients)
- **Importateur/Exportateur** : Acteur économique qui effectue ses déclarations **pour son propre compte**

**📋 Comparaison des Responsabilités :**

| Aspect | Transitaire | Importateur/Exportateur |
|--------|-------------|-------------------------|
| **Rôle Principal** | Intermédiaire professionnel | Acteur économique direct |
| **Représentation** | Au nom de ses clients | En son propre nom |
| **Responsabilité Légale** | Représentation légale | Responsabilité directe |
| **Accès aux Dossiers** | Dossiers de ses clients | Ses propres dossiers uniquement |
| **Expertise** | Spécialiste du transit | Utilisateur final |

#### 1.2.2 Acteurs Principaux

**👤 Transitaire**
- **Rôle** : Intermédiaire professionnel qui effectue les déclarations pour le compte d'autrui
- **Responsabilités** :
  - Création et gestion des déclarations d'importation pour ses clients
  - Saisie des informations commerciales et logistiques au nom des importateurs/exportateurs
  - Suivi du statut des dossiers de ses clients
  - Génération des documents requis
  - Représentation légale des importateurs/exportateurs auprès des autorités
- **Accès** : Interface complète (CRUD sur tous les éléments de ses clients)

**👤 Importateur/Exportateur**
- **Rôle** : Acteur économique qui effectue ses propres déclarations
- **Responsabilités** :
  - Création directe de ses propres déclarations d'importation
  - Saisie de ses informations commerciales et logistiques
  - Consultation et suivi de ses dossiers
  - Validation de ses informations saisies
  - Suivi du processus de validation de ses déclarations
- **Accès** : Création et consultation de ses propres dossiers uniquement



**👤 Directions du Commerce**
- **Rôle** : Direction gouvernementale chargée du contrôle commercial
- **Responsabilités** :
  - Validation des déclarations d'importation
  - Contrôle de la conformité commerciale
  - Approbation ou rejet avec motifs
  - Mise à jour du statut des dossiers
- **Accès** : Consultation et validation des dossiers

**👤 Directions des Banques**
- **Rôle** : Direction bancaire chargée du contrôle financier
- **Responsabilités** :
  - Validation des aspects financiers des déclarations
  - Contrôle des devises et paiements
  - Approbation ou rejet avec motifs
  - Mise à jour du statut des dossiers
- **Accès** : Consultation et validation des dossiers

**👤 DGMREF (Direction Générale des Mines et de la Recherche Énergétique)**
- **Rôle** : Direction spécialisée pour les matières premières et énergétiques
- **Responsabilités** :
  - Validation des déclarations de matières premières
  - Contrôle des produits énergétiques
  - Approbation ou rejet avec motifs
  - Mise à jour du statut des dossiers
- **Accès** : Consultation et validation des dossiers

#### 1.2.2 Acteurs Secondaires

**👤 Administrateur Système**
- **Rôle** : Gestionnaire technique du système
- **Responsabilités** :
  - Maintenance du système
  - Gestion des utilisateurs et des droits
  - Monitoring et surveillance
- **Accès** : Accès complet au système


**🔗 Systèmes Externes**
- **Rôle** : Systèmes partenaires et intégrations
- **Responsabilités** :
  - Échange de données avec les systèmes douaniers nationaux
  - Intégration avec les systèmes bancaires
  - Communication avec les ports et aéroports
- **Accès** : API REST pour les échanges de données

### 1.4 Diagramme de Cas d'Utilisation

```
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                           SYSTÈME GUOT DOSSIER IMPORTATION                         │
├─────────────────────────────────────────────────────────────────────────────────────┤
│                                                                                     │
│  ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐                │
│  │   TRANSPORTEUR  │    │ IMPORTATEUR/    │    │ DIRECTIONS     │                │
│  │                 │    │ EXPORTATEUR     │    │ VALIDATION     │                │
│  └─────────────────┘    └─────────────────┘    └─────────────────┘                │
│           │                       │                       │                        │
│           ▼                       ▼                       ▼                        │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐ │
│  │                              CAS D'UTILISATION                                  │ │
│  │                                                                                 │ │
│  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐          │ │
│  │  │ Créer       │  │ Consulter   │  │ Modifier   │  │ Supprimer   │          │ │
│  │  │ Dossier     │  │ Dossier     │  │ Dossier    │  │ Dossier     │          │ │
│  │  └─────────────┘  └─────────────┘  └─────────────┘  └─────────────┘          │ │
│  │                                                                                 │ │
│  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐          │ │
│  │  │ Créer       │  │ Consulter   │  │ Modifier   │  │ Supprimer   │          │ │
│  │  │ Commande    │  │ Commande    │  │ Commande   │  │ Commande    │          │ │
│  │  └─────────────┘  └─────────────┘  └─────────────┘  └─────────────┘          │ │
│  │                                                                                 │ │
│  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐          │ │
│  │  │ Créer       │  │ Consulter   │  │ Modifier   │  │ Supprimer   │          │ │
│  │  │ Ligne       │  │ Ligne       │  │ Ligne      │  │ Ligne       │          │ │
│  │  │ Commande    │  │ Commande    │  │ Commande   │  │ Commande    │          │ │
│  │  └─────────────┘  └─────────────┘  └─────────────┘  └─────────────┘          │ │
│  │                                                                                 │ │
│  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐          │ │
│  │  │ Générer     │  │ Valider     │  │ Soumettre   │  │ Consulter   │          │ │
│  │  │ Numéro      │  │ Dossier     │  │ Dossier    │  │ Statistiques│          │ │
│  │  │ Dossier     │  │             │  │            │  │             │          │ │
│  │  └─────────────┘  └─────────────┘  └─────────────┘  └─────────────┘          │ │
│  │                                                                                 │ │
│  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐          │ │
│  │  │ Gérer       │  │ Gérer       │  │ Gérer       │  │ Gérer       │          │ │
│  │  │ Transport   │  │ Transport   │  │ Transport   │  │ Transport   │          │ │
│  │  │ Maritime    │  │ Aérien      │  │ Routier     │  │ Fluvial     │          │ │
│  │  └─────────────┘  └─────────────┘  └─────────────┘  └─────────────┘          │ │
│  └─────────────────────────────────────────────────────────────────────────────────┘ │
│                                                                                     │
│  ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐                │
│  │ ADMINISTRATEUR  │    │ ANALYSTE        │    │ SYSTÈMES        │                │
│  │ SYSTÈME         │    │ MÉTIER          │    │ EXTERNES        │                │
│  └─────────────────┘    └─────────────────┘    └─────────────────┘                │
│           │                       │                       │                        │
│           ▼                       ▼                       ▼                        │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐ │
│  │                              CAS D'UTILISATION                                  │ │
│  │                                                                                 │ │
│  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐          │ │
│  │  │ Gérer       │  │ Consulter   │  │ Générer    │  │ Échanger    │          │ │
│  │  │ Utilisateurs│  │ Logs        │  │ Rapports   │  │ Données     │          │ │
│  │  └─────────────┘  └─────────────┘  └─────────────┘  └─────────────┘          │ │
│  │                                                                                 │ │
│  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐          │ │
│  │  │ Monitorer   │  │ Configurer  │  │ Analyser   │  │ Intégrer    │          │ │
│  │  │ Système     │  │ Système     │  │ Statistiques│  │ API        │          │ │
│  │  └─────────────┘  └─────────────┘  └─────────────┘  └─────────────┘          │ │
│  └─────────────────────────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────────────────┘

**Acteurs et leurs Interactions :**
- **Transitaire** → Création et gestion complète des déclarations pour ses clients
- **Importateur/Exportateur** → Création et gestion de ses propres déclarations
- **Directions (Commerce/Banques/DGMREF)** → Validation et approbation avec motifs
- **Administrateur** → Maintenance système
- **Analyste** → Rapports et statistiques

### 1.3 Processus Métiers

#### 1.3.1 Processus d'Importation

Le processus d'importation géré par le SEG (Système Électronique GUOT) se déroule globalement comme suit :

**📋 Étape 1 : Obtention de la Facture**
- L'**Importateur** ou son **Transitaire** obtient une facture auprès de son fournisseur
- Cette facture contient les informations commerciales de base nécessaires à la déclaration

**📋 Étape 2 : Création de la Déclaration d'Importation**
- L'**Importateur** ou son **Transitaire** se connecte à la plateforme SEG
- Il réalise une **déclaration d'importation complète** selon le système douanier régie par l'OMC
- **Listing détaillé** de toutes les marchandises à importer au Congo incluant :
  - **Codes de position tarifaire** de chaque marchandise
  - **Caractéristiques détaillées** : poids, taille, couleurs, volume, etc.
  - **Informations commerciales** : valeur, devise, pays d'origine
  - **Informations logistiques** : mode de transport, port d'entrée

**📋 Étape 3 : Demande de Validation**
- L'**Importateur** réalise une **demande de validation** de sa déclaration
- Le système effectue une validation technique (complétude, format, cohérence)
- La déclaration est soumise aux autorités compétentes selon le type de marchandise

**📋 Étape 4 : Validation par les Acteurs Signataires**
Selon le type de marchandise, les **acteurs signataires** examinent la demande :

**🏦 Banque**
- Contrôle des aspects financiers
- Validation des devises et paiements
- Vérification de la conformité bancaire

**🏢 DDC (Direction du Commerce)**
- Contrôle de la conformité commerciale
- Validation des aspects réglementaires
- Vérification des licences commerciales

**🏭 DDCDG (Direction des Douanes et du Commerce)**
- Contrôle douanier spécifique
- Validation des codes tarifaires
- Vérification des réglementations douanières

**⛏️ DGMC (Direction Générale des Mines)**
- Contrôle spécialisé pour les matières premières
- Validation des produits miniers et énergétiques
- Vérification des autorisations minières

**📋 Étape 5 : Décision Électronique**
- Chaque acteur signataire appose **électroniquement** dans le SEG :
  - Son **accord** (validation positive)
  - Son **refus** (validation négative avec motifs)
- Le système enregistre la décision et met à jour le statut du dossier
- Notification automatique à l'importateur/transitaire

**🔄 Flux de Validation Multi-Niveaux :**

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   IMPORTATEUR   │    │   TRANSITAIRE   │    │   PLATEFORME    │
│                 │    │                 │    │      SEG        │
└─────────────────┘    └─────────────────┘    └─────────────────┘
         │                       │                       │
         │ 1. Obtient Facture    │                       │
         │ ─────────────────────►│                       │
         │                       │                       │
         │ 2. Crée Déclaration   │                       │
         │ ─────────────────────►│                       │
         │                       │                       │
         │                       │ 3. Saisie Complète    │
         │                       │ ─────────────────────►│
         │                       │ (Codes tarifaires,    │
         │                       │  caractéristiques)    │
         │                       │                       │
         │                       │ 4. Demande Validation│
         │                       │ ─────────────────────►│
         │                       │                       │
         │                       │ 5. Validation Technique│
         │                       │ ─────────────────────►│
         │                       │                       │
         │                       │ 6. Soumission aux     │
         │                       │    Acteurs Signataires│
         │                       │ ─────────────────────►│
         │                       │                       │
         │                       │ 7. Examen par :       │
         │                       │    - Banque           │
         │                       │    - DDC              │
         │                       │    - DDCDG            │
         │                       │    - DGMC             │
         │                       │                       │
         │                       │ 8. Décision Électronique│
         │                       │ (Accord/Refus + Motifs)│
         │                       │ ─────────────────────►│
         │                       │                       │
         │ 9. Notification       │                       │
         │ ─────────────────────►│                       │
```

**📊 Points de Contrôle Clés :**
- **Validation technique** : Complétude et format des données
- **Validation commerciale** : Conformité aux réglementations
- **Validation financière** : Aspects bancaires et devises
- **Validation douanière** : Codes tarifaires et réglementations
- **Validation spécialisée** : Matières premières et énergétiques

**⚡ Avantages du Processus :**
- **Digitalisation complète** : Plus de documents papier
- **Traçabilité** : Suivi complet de chaque étape
- **Rapidité** : Traitement électronique accéléré
- **Conformité** : Respect des réglementations OMC
- **Transparence** : Décisions avec motifs explicites
```

### 1.5 Diagramme de Séquence

#### 1.5.1 Création d'un Dossier d'Importation

```
┌─────────────┐    ┌─────────────┐    ┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│Transitaire  │    │   API       │    │Application  │    │  Domain     │    │Infrastructure│
│             │    │  Gateway    │    │  Service    │    │  Service    │    │  Service    │
└─────────────┘    └─────────────┘    └─────────────┘    └─────────────┘    └─────────────┘
      │                   │                   │                   │                   │
      │ 1. Créer Dossier  │                   │                   │                   │
      │ ──────────────────►│                   │                   │                   │
      │                   │                   │                   │                   │
      │                   │ 2. POST /api/    │                   │                   │
      │                   │ dossiers         │                   │                   │
      │                   │ ──────────────────►│                   │                   │
      │                   │                   │                   │                   │
      │                   │                   │ 3. CreateDossier   │                   │
      │                   │                   │ Command            │                   │
      │                   │                   │ ──────────────────►│                   │
      │                   │                   │                   │                   │
      │                   │                   │                   │ 4. Valider Données │
      │                   │                   │                   │ ──────────────────►│
      │                   │                   │                   │                   │
      │                   │                   │                   │ 5. Générer Numéro │
      │                   │                   │                   │ ──────────────────►│
      │                   │                   │                   │                   │
      │                   │                   │                   │ 6. Créer Entité   │
      │                   │                   │                   │ ──────────────────►│
      │                   │                   │                   │                   │
      │                   │                   │                   │ 7. Sauvegarder     │
      │                   │                   │                   │ ──────────────────►│
      │                   │                   │                   │                   │
      │                   │                   │                   │ 8. Retour ID      │
      │                   │                   │ ──────────────────►│                   │
      │                   │                   │                   │                   │
      │                   │                   │ 9. Retour DTO     │                   │
      │                   │ ──────────────────►│                   │                   │
      │                   │                   │                   │                   │
      │ 10. Dossier Créé  │                   │                   │                   │
      │ ──────────────────►│                   │                   │                   │
      │                   │                   │                   │                   │
```

#### 1.5.2 Consultation d'un Dossier

```
┌─────────────┐    ┌─────────────┐    ┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│Transitaire  │    │   API       │    │Application  │    │  Domain     │    │Infrastructure│
│             │    │  Gateway    │    │  Service    │    │  Service    │    │  Service    │
└─────────────┘    └─────────────┘    └─────────────┘    └─────────────┘    └─────────────┘
      │                   │                   │                   │                   │
      │ 1. Consulter       │                   │                   │                   │
      │ Dossier           │                   │                   │                   │
      │ ──────────────────►│                   │                   │                   │
      │                   │                   │                   │                   │
      │                   │ 2. GET /api/      │                   │                   │
      │                   │ dossiers/{id}    │                   │                   │
      │                   │ ──────────────────►│                   │                   │
      │                   │                   │                   │                   │
      │                   │                   │ 3. GetDossier    │                   │
      │                   │                   │ Query              │                   │
      │                   │                   │ ──────────────────►│                   │
      │                   │                   │                   │                   │
      │                   │                   │                   │ 4. Récupérer      │
      │                   │                   │                   │ Dossier            │
      │                   │                   │                   │ ──────────────────►│
      │                   │                   │                   │                   │
      │                   │                   │                   │ 5. Charger        │
      │                   │                   │                   │ Relations          │
      │                   │                   │                   │ ──────────────────►│
      │                   │                   │                   │                   │
      │                   │                   │                   │ 6. Retour Entité  │
      │                   │                   │ ──────────────────►│                   │
      │                   │                   │                   │                   │
      │                   │                   │ 7. Mapping DTO    │                   │
      │                   │ ──────────────────►│                   │                   │
      │                   │                   │                   │                   │
      │ 8. Dossier        │                   │                   │                   │
      │ Retourné          │                   │                   │                   │
      │ ──────────────────►│                   │                   │                   │
      │                   │                   │                   │                   │
```

### 1.6 Diagramme de Composant

```
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                           ARCHITECTURE DES COMPOSANTS                             │
├─────────────────────────────────────────────────────────────────────────────────────┤
│                                                                                     │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐ │
│  │                           COUCHE PRÉSENTATION                                  │ │
│  │                                                                                 │ │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐                │ │
│  │  │ DossierController│  │CommandeController│  │LigneCommande    │                │ │
│  │  │                 │  │                 │  │Controller       │                │ │
│  │  │ • GET /dossiers │  │ • GET /commandes│  │ • GET /lignes   │                │ │
│  │  │ • POST /dossiers│  │ • POST /commandes│  │ • POST /lignes  │                │ │
│  │  │ • PUT /dossiers │  │ • PUT /commandes│  │ • PUT /lignes   │                │ │
│  │  │ • DELETE /dossiers│  │ • DELETE /commandes│  │ • DELETE /lignes │                │ │
│  │  └─────────────────┘  └─────────────────┘  └─────────────────┘                │ │
│  │                                                                                 │ │
│  │  ┌─────────────────────────────────────────────────────────────────────────────┐ │ │
│  │  │                              PORTAL ANGULAR                                │ │ │
│  │  │                                                                             │ │ │
│  │  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐            │ │ │
│  │  │  │ DossierModule   │  │ CommandeModule  │  │ LigneModule     │            │ │ │
│  │  │  │                 │  │                 │  │                 │            │ │ │
│  │  │  │ • DossierList   │  │ • CommandeList  │  │ • LigneList     │            │ │ │
│  │  │  │ • DossierForm   │  │ • CommandeForm  │  │ • LigneForm     │            │ │ │
│  │  │  │ • DossierDetail │  │ • CommandeDetail│  │ • LigneDetail   │            │ │ │
│  │  │  └─────────────────┘  └─────────────────┘  └─────────────────┘            │ │ │
│  │  └─────────────────────────────────────────────────────────────────────────────┘ │ │
│  └─────────────────────────────────────────────────────────────────────────────────┘ │
│                                                                                     │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐ │
│  │                           COUCHE APPLICATION                                   │ │
│  │                                                                                 │ │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐                │ │
│  │  │ DossierService  │  │ CommandeService │  │ LigneService    │                │ │
│  │  │                 │  │                 │  │                 │                │ │
│  │  │ • CreateAsync   │  │ • CreateAsync   │  │ • CreateAsync   │                │ │
│  │  │ • GetByIdAsync  │  │ • GetByIdAsync  │  │ • GetByIdAsync  │                │ │
│  │  │ • UpdateAsync   │  │ • UpdateAsync   │  │ • UpdateAsync   │                │ │
│  │  │ • DeleteAsync   │  │ • DeleteAsync   │  │ • DeleteAsync   │                │ │
│  │  └─────────────────┘  └─────────────────┘  └─────────────────┘                │ │
│  │                                                                                 │ │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐                │ │
│  │  │ DossierNumber   │  │ AutoMapper     │  │ FluentValidation│                │ │
│  │  │ Generator       │  │                │  │                 │                │ │
│  │  │                 │  │ • Mapping      │  │ • Validation    │                │ │
│  │  │ • GenerateAsync│  │ • Configuration│  │ • Rules         │                │ │
│  │  └─────────────────┘  └─────────────────┘  └─────────────────┘                │ │
│  │                                                                                 │ │
│  │  ┌─────────────────────────────────────────────────────────────────────────────┐ │ │
│  │  │                              CQRS PATTERN                                  │ │ │
│  │  │                                                                             │ │ │
│  │  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐            │ │ │
│  │  │  │   COMMANDS      │  │    QUERIES      │  │    HANDLERS     │            │ │ │
│  │  │  │                 │  │                 │  │                 │            │ │ │
│  │  │  │ • CreateDossier│  │ • GetAllDossiers│  │ • CreateHandler │            │ │ │
│  │  │  │ • UpdateDossier│  │ • GetDossierById│  │ • UpdateHandler │            │ │ │
│  │  │  │ • DeleteDossier│  │ • GetDossierByNo│  │ • DeleteHandler │            │ │ │
│  │  │  └─────────────────┘  └─────────────────┘  └─────────────────┘            │ │ │
│  │  └─────────────────────────────────────────────────────────────────────────────┘ │ │
│  └─────────────────────────────────────────────────────────────────────────────────┘ │
│                                                                                     │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐ │
│  │                             COUCHE DOMAINE                                     │ │
│  │                                                                                 │ │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐                │ │
│  │  │     Dossier    │  │    Commande     │  │ LignesCommande  │                │ │
│  │  │                 │  │                 │  │                 │                │ │
│  │  │ • ID            │  │ • ID            │  │ • ID            │                │ │
│  │  │ • NoDossier     │  │ • DossierId     │  │ • CommandeId    │                │ │
│  │  │ • Type          │  │ • NoFacture     │  │ • NoLigne       │                │ │
│  │  │ • Etat          │  │ • Intitule      │  │ • Désignation   │                │ │
│  │  │ • Transitaire   │  │ • Incoterm      │  │ • Marque       │                │ │
│  │  └─────────────────┘  └─────────────────┘  └─────────────────┘                │ │
│  │                                                                                 │ │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐                │ │
│  │  │    Maritime    │  │     Aerien      │  │    Routier      │                │ │
│  │  │                 │  │                 │  │                 │                │ │
│  │  │ • PortEmb       │  │ • AeroEmb       │  │ • RouteNat      │                │ │
│  │  │ • PortDeb       │  │ • AeroDeb       │  │                 │                │ │
│  │  └─────────────────┘  └─────────────────┘  └─────────────────┘                │ │
│  │                                                                                 │ │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐                │ │
│  │  │    Fluvial     │  │   Interfaces    │  │    Enums        │                │ │
│  │  │                 │  │                 │  │                 │                │ │
│  │  │ • FleuveEmb     │  │ • IDossierRepo  │  │ • TypeDossier   │                │ │
│  │  │ • FleuveDeb     │  │ • ICommandeRepo │  │ • EtatDossier   │                │ │
│  │  └─────────────────┘  └─────────────────┘  └─────────────────┘                │ │
│  └─────────────────────────────────────────────────────────────────────────────────┘ │
│                                                                                     │
│  ┌─────────────────────────────────────────────────────────────────────────────────┐ │
│  │                          COUCHE INFRASTRUCTURE                                 │ │
│  │                                                                                 │ │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐                │ │
│  │  │ DossierDbContext│  │   Repositories  │  │   Migrations    │                │ │
│  │  │                 │  │                 │  │                 │                │ │
│  │  │ • DbSet<Dossier>│  │ • DossierRepo   │  │ • EF Core       │                │ │
│  │  │ • DbSet<Commande>│  │ • CommandeRepo  │  │ • Auto Migrate  │                │ │
│  │  │ • DbSet<Lignes> │  │ • LigneRepo     │  │ • Versioning   │                │ │
│  │  └─────────────────┘  └─────────────────┘  └─────────────────┘                │ │
│  │                                                                                 │ │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐                │ │
│  │  │   SQL Server   │  │   Docker        │  │   Health Check  │                │ │
│  │  │                 │  │                 │  │                 │                │ │
│  │  │ • Database     │  │ • Container     │  │ • DB Check      │                │ │
│  │  │ • Stored Proc  │  │ • Volume        │  │ • API Check     │                │ │
│  │  │ • Triggers      │  │ • Network       │  │ • Monitoring    │                │ │
│  │  └─────────────────┘  └─────────────────┘  └─────────────────┘                │ │
│  └─────────────────────────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────────────────┘
```

### 1.7 Schéma de Flux

#### 1.7.1 Flux Principal de Création de Dossier

```
┌─────────────────┐
│   DÉBUT         │
└─────────┬───────┘
          │
          ▼
┌─────────────────┐
│ Transitaire     │
│ Saisit          │
│ Informations    │
└─────────┬───────┘
          │
          ▼
┌─────────────────┐
│ Validation      │
│ Données         │
│ Métier          │
└─────────┬───────┘
          │
          ▼
┌─────────────────┐
│ Génération      │
│ Numéro          │
│ Dossier         │
└─────────┬───────┘
          │
          ▼
┌─────────────────┐
│ Création        │
│ Entité          │
│ Dossier         │
└─────────┬───────┘
          │
          ▼
┌─────────────────┐
│ Sauvegarde      │
│ Base de         │
│ Données         │
└─────────┬───────┘
          │
          ▼
┌─────────────────┐
│ Retour          │
│ Numéro          │
│ Dossier         │
└─────────┬───────┘
          │
          ▼
┌─────────────────┐
│   FIN           │
└─────────────────┘
```

#### 1.7.2 Flux de Validation et Approbation

```
┌─────────────────┐
│   DÉBUT         │
└─────────┬───────┘
          │
          ▼
┌─────────────────┐
│ Dossier         │
│ Soumis          │
└─────────┬───────┘
          │
          ▼
┌─────────────────┐
│ Agent Douanes   │
│ Consulte        │
│ Dossier         │
└─────────┬───────┘
          │
          ▼
┌─────────────────┐
│ Validation      │
│ Conformité      │
│ Réglementaire   │
└─────────┬───────┘
          │
          ▼
┌─────────────────┐
│ Décision        │
│ Agent           │
└─────────┬───────┘
          │
          ▼
    ┌─────┴─────┐
    │           │
    ▼           ▼
┌─────────┐ ┌─────────┐
│Approuvé │ │ Rejeté  │
└────┬────┘ └────┬────┘
     │           │
     ▼           ▼
┌─────────┐ ┌─────────┐
│Mise à   │ │Retour   │
│Jour     │ │Transit. │
│Statut   │ │         │
└────┬────┘ └────┬────┘
     │           │
     └─────┬─────┘
           │
           ▼
┌─────────────────┐
│   FIN           │
└─────────────────┘
```

### 1.8 Technologies Utilisées

#### 1.8.1 Backend (.NET 8)

**Framework et Runtime :**
- **.NET 8.0** : Dernière version LTS avec support jusqu'en 2026
- **ASP.NET Core Web API** : Framework moderne pour la création d'APIs RESTful
- **C# 12** : Langage avec fonctionnalités avancées (records, pattern matching, etc.)

**Persistance et ORM :**
- **Entity Framework Core 8** : ORM moderne avec support des migrations automatiques
- **SQL Server 2022** : SGBDR d'entreprise avec support des contraintes avancées
- **Migrations EF Core** : Gestion automatique des schémas de base de données

**Patterns et Bibliothèques :**
- **MediatR** : Implémentation du pattern Mediator pour CQRS
- **AutoMapper** : Mapping automatique entre entités et DTOs
- **FluentValidation** : Validation des données avec règles métier personnalisées
- **Dependency Injection** : Gestion des dépendances intégrée à .NET

#### 1.8.2 Frontend (Angular)

**Framework :**
- **Angular 17** : Framework moderne pour applications web
- **TypeScript** : Langage typé pour le développement frontend
- **RxJS** : Gestion des observables et programmation réactive

**UI/UX :**
- **Angular Material** : Composants UI modernes et accessibles
- **SCSS** : Préprocesseur CSS pour les styles avancés
- **Responsive Design** : Interface adaptative pour tous les écrans

#### 1.8.3 Infrastructure et Déploiement

**Containerisation :**
- **Docker** : Containerisation de l'application et de la base de données
- **Docker Compose** : Orchestration des services (API + SQL Server)
- **Multi-stage builds** : Optimisation des images Docker

**Base de Données :**
- **SQL Server 2022** : SGBDR d'entreprise
- **Volume Docker** : Persistance des données
- **Health Checks** : Monitoring de la santé du service

**Réseau :**
- **Docker Network** : Communication inter-services
- **Port Mapping** : Exposition contrôlée des ports

#### 1.8.4 Outils de Développement

**Documentation et Tests :**
- **Swagger/OpenAPI** : Documentation automatique de l'API
- **xUnit** : Framework de tests unitaires
- **Moq** : Framework de mocking pour les tests

**Monitoring et Logging :**
- **Health Checks** : Monitoring de la santé du service
- **Logging structuré** : Traçabilité avec différents niveaux de log
- **Console Logging** : Logs pour le développement

**Configuration :**
- **appsettings.json** : Configuration de l'application
- **Environment Variables** : Variables d'environnement pour Docker
- **CORS** : Configuration Cross-Origin Resource Sharing

#### 1.8.5 Architecture et Patterns

**Architecture :**
- **Clean Architecture** : Séparation claire des responsabilités
- **CQRS** : Command Query Responsibility Segregation
- **Repository Pattern** : Abstraction de la couche données
- **Dependency Injection** : Inversion de contrôle

**Sécurité :**
- **CORS** : Configuration pour les requêtes cross-origin
- **Validation** : Validation des données d'entrée
- **Audit Trail** : Traçabilité des modifications

**Performance :**
- **Lazy Loading** : Relations Entity Framework
- **Calculs automatiques** : Champs calculés en base de données
- **Indexation** : Clés primaires et étrangères optimisées

---

## 2. ARCHITECTURE TECHNIQUE

### 2.1 Architecture Clean Architecture avec CQRS

#### 2.1.1 Principes de Clean Architecture
Le microservice suit les principes de **Clean Architecture** définis par Robert C. Martin, garantissant une séparation claire des responsabilités et une indépendance des couches :

**Couches et Responsabilités :**
- **Presentation Layer** : Contrôleurs API, gestion des requêtes HTTP
- **Application Layer** : Logique métier, orchestration des opérations
- **Domain Layer** : Entités métier, règles de gestion, interfaces
- **Infrastructure Layer** : Persistance, services externes, configuration

**Avantages de cette Architecture :**
- **Testabilité** : Chaque couche peut être testée indépendamment
- **Maintenabilité** : Modifications localisées sans impact sur l'ensemble
- **Évolutivité** : Ajout de fonctionnalités sans refactoring majeur
- **Indépendance** : Changement de technologie sans affecter le domaine métier

#### 2.1.2 Pattern CQRS (Command Query Responsibility Segregation)
L'implémentation du pattern **CQRS** avec MediatR sépare clairement les opérations de lecture et d'écriture :

**Commands (Opérations de Modification) :**
```csharp
// Exemple de commande de création
public class CreateDossierCommand : ICommand<Guid>, IRequest<Guid>
{
    public Guid Transitaire { get; set; }
    public string? ImportateurNom { get; set; }
    // ... autres propriétés
}

// Exemple de commande de mise à jour
public class UpdateCommandeCommand : ICommand<bool>, IRequest<bool>
{
    public Guid ID { get; set; }
    public string NoFacture { get; set; }
    // ... autres propriétés
}
```

**Queries (Opérations de Lecture) :**
```csharp
// Exemple de requête simple
public class GetAllDossiersQuery : IQuery<IEnumerable<DossierDto>>, IRequest<IEnumerable<DossierDto>>
{
    // Pas de propriétés pour une requête de lecture simple
}

// Exemple de requête avec filtres
public class GetDossiersByTypeQuery : IQuery<IEnumerable<DossierDto>>, IRequest<IEnumerable<DossierDto>>
{
    public string Type { get; set; }
    public DateTime? DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
}
```

**Handlers (Traitement des Commandes et Requêtes) :**
```csharp
// Handler pour la création de dossier
public class CreateDossierCommandHandler : IRequestHandler<CreateDossierCommand, Guid>
{
    private readonly IDossierRepository _repository;
    private readonly IMapper _mapper;
    private readonly DossierNumberGenerator _numberGenerator;

    public async Task<Guid> Handle(CreateDossierCommand request, CancellationToken cancellationToken)
    {
        // Validation métier
        // Mapping vers l'entité
        // Génération du numéro de dossier
        // Persistance
        // Retour de l'ID créé
    }
}
```

### 2.2 Technologies Utilisées

#### 2.2.1 Framework et Runtime
- **.NET 8.0** : Dernière version LTS avec support jusqu'en 2026
- **ASP.NET Core Web API** : Framework moderne pour la création d'APIs RESTful
- **C# 12** : Langage avec fonctionnalités avancées (records, pattern matching, etc.)

#### 2.2.2 Persistance et ORM
- **Entity Framework Core 8** : ORM moderne avec support des migrations automatiques
- **SQL Server 2022** : SGBDR d'entreprise avec support des contraintes avancées
- **Migrations EF Core** : Gestion automatique des schémas de base de données

#### 2.2.3 Patterns et Bibliothèques
- **MediatR** : Implémentation du pattern Mediator pour CQRS
- **AutoMapper** : Mapping automatique entre entités et DTOs
- **FluentValidation** : Validation des données avec règles métier personnalisées
- **Dependency Injection** : Gestion des dépendances intégrée à .NET

#### 2.2.4 Containerisation et Déploiement
- **Docker** : Containerisation de l'application et de la base de données
- **Docker Compose** : Orchestration des services (API + SQL Server)
- **Multi-stage builds** : Optimisation des images Docker

#### 2.2.5 Outils de Développement
- **Swagger/OpenAPI** : Documentation automatique de l'API
- **Health Checks** : Monitoring de la santé du service
- **Logging structuré** : Traçabilité avec différents niveaux de log

### 2.3 Structure du Projet

#### 2.3.1 Organisation des Couches
```
DeclarationImportationService/
├── DeclarationImportationService.API/           # Couche Présentation
│   ├── Controllers/                       # Contrôleurs API REST
│   ├── Program.cs                         # Configuration et démarrage
│   ├── appsettings.json                   # Configuration de l'application
│   └── Dockerfile                         # Configuration Docker
│
├── DeclarationImportationService.Application/    # Couche Application
│   ├── Commands/                          # Commandes CQRS
│   ├── Queries/                           # Requêtes CQRS
│   ├── Services/                          # Services métier
│   ├── DTOs/                              # Objets de transfert
│   ├── Mappings/                          # Configuration AutoMapper
│   ├── Validators/                        # Validation FluentValidation
│   └── Interfaces/                        # Contrats des services
│
├── DeclarationImportationService.Domain/         # Couche Domaine
│   ├── Models/                            # Entités métier
│   ├── Interfaces/                        # Contrats des repositories
│   ├── Enums/                             # Énumérations métier
│   └── Commons/                           # Classes de base communes
│
├── DeclarationImportationService.Infrastructure/ # Couche Infrastructure
│   ├── Data/                              # DbContext et configuration EF
│   ├── Repositories/                      # Implémentation des repositories
│   ├── Migrations/                        # Migrations de base de données
│   └── Auth/                              # Configuration d'authentification
│
├── DeclarationImportationService.Tests/          # Tests unitaires et d'intégration
│   ├── Services/                          # Tests des services métier
│   └── Controllers/                       # Tests des contrôleurs
│
└── guot-portal/                           # Interface utilisateur Angular
    ├── src/                                # Code source Angular
    ├── package.json                        # Dépendances frontend
    └── angular.json                        # Configuration Angular
```

#### 2.3.2 Séparation des Responsabilités
- **API Layer** : Gestion des requêtes HTTP, validation des entrées, formatage des réponses
- **Application Layer** : Orchestration des opérations métier, validation des règles métier
- **Domain Layer** : Entités métier, règles de gestion, interfaces des repositories
- **Infrastructure Layer** : Persistance des données, services externes, configuration

---

## 3. MODÈLES DE DOMAINE

### 3.1 Entités Principales

#### 3.1.1 Entité Dossier
L'entité **Dossier** représente le cœur du système, encapsulant toutes les informations relatives à une opération d'importation.

**Propriétés Métier :**
```csharp
public class Dossier : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    [StringLength(50)]
    public string? NoDossier { get; set; }  // Format : DI-XXXXXX-MA/AR/RO/FL

    [Required]
    public string? Type { get; set; }        // Importation (périmètre actuel)

    [Required]
    public int Etat { get; set; } = 42;      // État par défaut

    [Required]
    public Guid Transitaire { get; set; }    // Référence vers le transitaire

    // Informations Importateur
    public string? ImportateurNom { get; set; }
    public string? ImportateurAdresse { get; set; }
    public string? ImportateurPays { get; set; }
    public string? ImportateurNIU { get; set; }           // Numéro d'Identification Unique
    public string? ImportateurCoordonnees { get; set; }
    public string? ImportateurRaisonSociale { get; set; }
    public string? ImportateurNoRC { get; set; }          // Numéro de Registre de Commerce
    public string? ImportateurNoCodeActivite { get; set; }

    // Informations Exportateur
    public string? ExportateurNom { get; set; }
    public string? ExportateurAdresse { get; set; }
    public string? ExportateurPays { get; set; }
    public string? ExportateurNIU { get; set; }
    public string? ExportateurCoordonnees { get; set; }
    public string? ExportateurRaisonSociale { get; set; }
    public string? ExportateurNoRC { get; set; }
    public string? ExportateurNoCodeActivite { get; set; }

    // Dates et Informations Métier
    public DateTime? DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public string? Departement { get; set; }
    public string? Module { get; set; }

    // Relations
    public virtual Commande? Commande { get; set; }        // Relation 1:1 avec Commande
}
```

**Règles Métier :**
- **Numéro de dossier** : Généré automatiquement selon le format DI-XXXXXX-MA/AR/RO/FL
- **État par défaut** : 42 (état initial du dossier)
- **Relation obligatoire** : Chaque dossier doit avoir exactement une commande
- **Validation** : Les informations importateur/exportateur sont obligatoires selon le type

#### 3.1.2 Entité Commande
L'entité **Commande** représente les détails commerciaux et logistiques d'une opération d'importation.

**Propriétés Métier :**
```csharp
public class Commande : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    [Required]
    public Guid DossierId { get; set; }

    // Informations Commerciales
    [Required]
    [StringLength(250)]
    public string NoFacture { get; set; }

    [Required]
    [StringLength(250)]
    public string Intitule { get; set; }

    [Required]
    public string Incoterm { get; set; }        // EXW, FCA, CPT, CIP, DAP, DPU, DDP

    [Required]
    public string Devise { get; set; }          // USD, EUR, XAF, etc.

    // Informations Géographiques
    [Required]
    public string PaysProvenance { get; set; }
    [Required]
    public string PaysDebarquement { get; set; }
    [Required]
    public string PaysDestination { get; set; }
    [Required]
    [StringLength(250)]
    public string DestinationFinale { get; set; }

    // Informations Douanières
    [Required]
    public string RelationsFournisseur { get; set; }
    [Required]
    public string BureauDedouanement { get; set; }
    [Required]
    public string DomicilBanque { get; set; }
    [Required]
    [StringLength(250)]
    public string DomicilNoCompte { get; set; }

    // Coûts et Charges
    public decimal? FretDevise { get; set; }
    public decimal? FretFCFA { get; set; }
    public decimal? AssuranceDevise { get; set; }
    public long? AssuranceFCFA { get; set; }
    public decimal? AutresChargesDevise { get; set; }
    public decimal? AutresChargesFCFA { get; set; }

    // Calculs Automatiques (champs calculés)
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal? MasseBrute { get; set; }
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal? MasseNette { get; set; }
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal? ValeurDevise { get; set; }
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal? ValeurFCFA { get; set; }
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal? Volume { get; set; }

    // Relations
    public virtual Dossier Dossier { get; set; }
    public virtual ICollection<LignesCommande> LignesCommandes { get; set; } = new List<LignesCommande>();
    
    // Relations Polymorphiques avec les Modes de Transport
    public virtual Maritime? Maritime { get; set; }
    public virtual Aerien? Aerien { get; set; }
    public virtual Routier? Routier { get; set; }
    public virtual Fluvial? Fluvial { get; set; }
}
```

**Règles Métier :**
- **Relation 1:1** : Chaque commande appartient à exactement un dossier
- **Champs calculés** : Masse, valeur et volume calculés automatiquement
- **Incoterms** : Validation selon les standards internationaux
- **Devises** : Support multi-devises avec conversion FCFA

#### 3.1.3 Entité LignesCommande
L'entité **LignesCommande** représente le détail des articles dans une commande.

**Propriétés Métier :**
```csharp
public class LignesCommande : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    [Required]
    public Guid CommandeId { get; set; }

    // Informations de Ligne
    [Required]
    public int NoLigne { get; set; }

    [Required]
    public long PositionTarifaire { get; set; }    // Code SH (Système Harmonisé)

    [Required]
    [StringLength(250)]
    public string Désignation { get; set; }

    [Required]
    [StringLength(250)]
    public string Marque { get; set; }

    [Required]
    [StringLength(250)]
    public string Colisage { get; set; }

    // Mesures et Quantités
    public decimal? MasseBrute { get; set; }
    public decimal? MasseNette { get; set; }
    public decimal? Volume { get; set; }
    public decimal? Quantite { get; set; }
    public decimal? PrixUnitaire { get; set; }

    // Valeurs
    public decimal? ValeurDevise { get; set; }
    public decimal? ValeurFCFA { get; set; }

    // Informations Supplémentaires
    public string? UniteStatistique { get; set; }
    public string? PaysOrigne { get; set; }

    // Relations
    public virtual Commande Commande { get; set; }
}
```

**Règles Métier :**
- **Numérotation** : Lignes numérotées séquentiellement dans la commande
- **Position tarifaire** : Code SH obligatoire pour la classification douanière
- **Calculs** : Valeurs calculées automatiquement (quantité × prix unitaire)

### 3.2 Modes de Transport Spécialisés

Le système implémente un pattern **polymorphique** pour gérer les différents modes de transport, permettant une extensibilité et une maintenance facilitées.

#### 3.2.1 Transport Maritime
```csharp
public class Maritime : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    [Required]
    public Guid CommandeId { get; set; }

    // Informations Maritimes
    [Required]
    public string PortEmbarquement { get; set; }    // Port de départ
    [Required]
    public string PortDebarquement { get; set; }    // Port d'arrivée

    // Relations
    [ForeignKey("CommandeId")]
    public virtual Commande Commande { get; set; }
}
```

**Cas d'Usage :**
- Importation de conteneurs maritimes
- Importation de matières premières
- Transport de marchandises en vrac

#### 3.2.2 Transport Aérien
```csharp
public class Aerien : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    [Required]
    public Guid CommandeId { get; set; }

    // Informations Aériennes
    [Required]
    public string AeroportEmbarquement { get; set; }    // Aéroport de départ
    [Required]
    public string AeroportDebarquement { get; set; }    // Aéroport d'arrivée

    // Relations
    [ForeignKey("CommandeId")]
    public virtual Commande Commande { get; set; }
}
```

**Cas d'Usage :**
- Transport de marchandises périssables
- Importation de produits de haute valeur
- Importation de produits manufacturés

#### 3.2.3 Transport Routier
```csharp
public class Routier : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    [Required]
    public Guid CommandeId { get; set; }

    // Informations Routières
    [Required]
    public string RouteNationale { get; set; }    // Route nationale utilisée

    // Relations
    [ForeignKey("CommandeId")]
    public virtual Commande Commande { get; set; }
}
```

**Cas d'Usage :**
- Transport transfrontalier avec les pays voisins
- Distribution nationale des marchandises
- Transport de conteneurs par camion

#### 3.2.4 Transport Fluvial
```csharp
public class Fluvial : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    [Required]
    public Guid CommandeId { get; set; }

    // Informations Fluviales
    [Required]
    public string FleuveEmbarquement { get; set; }    // Point d'embarquement fluvial
    [Required]
    public string FleuveDebarquement { get; set; }    // Point de débarquement fluvial

    // Relations
    [ForeignKey("CommandeId")]
    public virtual Commande Commande { get; set; }
}
```

**Cas d'Usage :**
- Transport sur le fleuve Congo et ses affluents
- Commerce avec les régions intérieures
- Transport de marchandises en vrac

### 3.3 Relations et Contraintes

#### 3.3.1 Architecture Polymorphique
```csharp
// Dans le modèle Commande
public virtual Maritime? Maritime { get; set; }
public virtual Aerien? Aerien { get; set; }
public virtual Routier? Routier { get; set; }
public virtual Fluvial? Fluvial { get; set; }

// Chaque commande ne peut avoir qu'un seul mode de transport
// Cette contrainte est garantie par des contraintes uniques en base
```

#### 3.3.2 Mapping AutoMapper
```csharp
// Configuration du mapping pour les relations polymorphiques
CreateMap<Commande, CommandeDetailDto>()
    .ForMember(dest => dest.PortEmbarquement, opt => opt.MapFrom((src, dest) => src.Maritime?.PortEmbarquement))
    .ForMember(dest => dest.PortDebarquement, opt => opt.MapFrom((src, dest) => src.Maritime?.PortDebarquement))
    .ForMember(dest => dest.AeroportEmbarquement, opt => opt.MapFrom((src, dest) => src.Aerien?.AeroportEmbarquement))
    .ForMember(dest => dest.AeroportDebarquement, opt => opt.MapFrom((src, dest) => src.Aerien?.AeroportDebarquement))
    .ForMember(dest => dest.RouteNationale, opt => opt.MapFrom((src, dest) => src.Routier?.RouteNationale))
    .ForMember(dest => dest.FleuveEmbarquement, opt => opt.MapFrom((src, dest) => src.Fluvial?.FleuveEmbarquement));
```

#### 3.3.3 Contraintes de Base de Données
```sql
-- Contrainte d'unicité pour garantir la relation 1:1
CONSTRAINT [UQ_Commandes_DossierId] UNIQUE ([DossierId])

-- Contraintes d'unicité pour les modes de transport
CONSTRAINT [UQ_Maritimes_CommandeId] UNIQUE ([CommandeId])
CONSTRAINT [UQ_Aeriens_CommandeId] UNIQUE ([CommandeId])
CONSTRAINT [UQ_Routiers_CommandeId] UNIQUE ([CommandeId])
CONSTRAINT [UQ_Fluvials_CommandeId] UNIQUE ([CommandeId])
```

### 3.4 Avantages de cette Architecture

#### 3.4.1 Extensibilité
- **Nouveaux modes de transport** : Ajout facile sans modification du modèle principal
- **Propriétés spécifiques** : Chaque mode peut avoir ses propres attributs
- **Validation métier** : Règles spécifiques par mode de transport

#### 3.4.2 Maintenance
- **Séparation des responsabilités** : Chaque entité a un rôle précis
- **Tests unitaires** : Chaque mode peut être testé indépendamment
- **Évolution** : Modifications d'un mode n'affectent pas les autres

#### 3.4.3 Performance
- **Chargement à la demande** : Seules les informations nécessaires sont chargées
- **Indexation optimisée** : Chaque table peut être optimisée selon ses besoins
- **Requêtes ciblées** : Filtrage efficace par mode de transport

---

## 4. COUCHE APPLICATION

### 4.1 Pattern CQRS
L'application utilise le pattern **Command Query Responsibility Segregation** :

- **Commands** : Pour les opérations de modification (Create, Update, Delete)
- **Queries** : Pour les opérations de lecture
- **Handlers** : Pour traiter les commandes et requêtes

#### 4.1.1 Implémentation avec MediatR
```csharp
// Exemple de Command
public class CreateDossierCommand : ICommand<Guid>, IRequest<Guid>
{
    public Guid Transitaire { get; set; }
    public string? ImportateurNom { get; set; }
    public string? ImportateurAdresse { get; set; }
    public string? ImportateurPays { get; set; }
    public string? ImportateurNIU { get; set; }
    public string? ImportateurCoordonnees { get; set; }
    public string? ImportateurRaisonSociale { get; set; }
    public string? ImportateurNoRC { get; set; }
    public string? ImportateurNoCodeActivite { get; set; }
    // ... autres propriétés
    public string? Departement { get; set; }
    public string? Module { get; set; }
}

// Exemple de Query
public class GetAllDossiersQuery : IQuery<IEnumerable<DossierDto>>, IRequest<IEnumerable<DossierDto>>
{
    // Pas de propriétés pour une requête de lecture simple
}
```

#### 4.1.2 Handlers CQRS
```csharp
// Handler pour CreateDossierCommand
public class CreateDossierCommandHandler : IRequestHandler<CreateDossierCommand, Guid>
{
    private readonly IDossierRepository _repository;
    private readonly IMapper _mapper;

    public CreateDossierCommandHandler(IDossierRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = _mapper.Map<Dossier>(request);
        var createdDossier = await _repository.CreateAsync(dossier);
        return createdDossier.ID;
    }
}
```

### 4.2 Services Principaux

#### 4.2.1 DossierService
- Création, lecture, mise à jour, suppression des dossiers
- Génération automatique des numéros de dossier
- Gestion des types de dossier

**Génération Automatique des Numéros de Dossier :**
```csharp
public class DossierNumberGenerator
{
    public async Task<string> GenerateDossierNumberAsync(int module)
    {
        // Récupérer le dernier dossier enregistré
        var dernierDossier = await _repository.GetLastDossierAsync();
        
        int dernierNumero = 0;
        if (dernierDossier != null && !string.IsNullOrEmpty(dernierDossier.NoDossier))
        {
            // Extraire le numéro à partir du format DI-XXXXXX-MA
            var segments = dernierDossier.NoDossier.Split('-');
            if (segments.Length == 3 && int.TryParse(segments[1], out int numero))
            {
                dernierNumero = numero;
            }
        }

        // Incrémenter et générer le nouveau numéro
        int nouveauNumero = dernierNumero + 1;
        
        // Déterminer le suffixe selon le module
        string suffixe = module switch
        {
            100 => "AR", // Aérien
            101 => "MA", // Maritime
            102 => "RO", // Routier
            103 => "FL", // Fluvial
            _ => "MA"   // Par défaut Maritime
        };

        return $"DI-{nouveauNumero:D6}-{suffixe}";
    }
}
```

**Format des Numéros de Dossier :**
- **DI-000001-AR** : Dossier Importation Aérien
- **DI-000002-MA** : Dossier Importation Maritime
- **DI-000003-RO** : Dossier Importation Routier
- **DI-000004-FL** : Dossier Importation Fluvial

#### 4.2.2 CommandeService
- Gestion complète du cycle de vie des commandes
- Calculs automatiques des valeurs et masses
- Gestion des modes de transport

**Calculs Automatiques en Base de Données :**
```csharp
// Champs calculés automatiquement par Entity Framework
[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
public decimal? MasseBrute { get; set; }

[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
public decimal? MasseNette { get; set; }

[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
public decimal? ValeurDevise { get; set; }

[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
public decimal? ValeurFCFA { get; set; }

[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
public decimal? Volume { get; set; }
```

**Gestion des Modes de Transport :**
```csharp
// Relation polymorphique avec les modes de transport
public Maritime? Maritime { get; set; } = null;
public Aerien? Aerien { get; set; } = null;
public Routier? Routier { get; set; } = null;
public Fluvial? Fluvial { get; set; } = null;

// Chaque mode de transport a ses propriétés spécifiques
public class Routier : BaseModel
{
    [Required]
    public Guid CommandeId { get; set; }
    
    [Required]
    public string RouteNationale { get; set; }
    
    [ForeignKey("CommandeId")]
    public Commande Commande { get; set; }
}
```

#### 4.2.3 LigneService
- Gestion des lignes de commande
- Calculs des totaux et sous-totaux

### 4.3 Validation
- Utilisation de FluentValidation pour la validation des commandes
- Validation des données métier avant traitement

### 4.4 Mapping avec AutoMapper
- **Configuration** : Mapping automatique entre entités et DTOs
- **Profils** : Configuration centralisée des mappings
- **Résolveurs personnalisés** : Logique de mapping complexe

**Configuration AutoMapper :**
```csharp
// Dans Program.cs
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Profil de mapping principal
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Mapping Dossier
        CreateMap<Dossier, DossierDto>()
            .ForMember(dest => dest.Commandes, opt => opt.MapFrom(src => src.Commandes));
        CreateMap<CreateDossierDto, Dossier>();
        CreateMap<DossierDto, Dossier>();
        CreateMap<CreateDossierCommand, Dossier>();

        // Mapping Commande avec résolveurs personnalisés
        CreateMap<Commande, CommandeDetailDto>()
            .ForMember(dest => dest.PortEmbarquement, opt => opt.MapFrom((src, dest) => src.Maritime?.PortEmbarquement))
            .ForMember(dest => dest.PortDebarquement, opt => opt.MapFrom((src, dest) => src.Maritime?.PortDebarquement))
            .ForMember(dest => dest.AeroportEmbarquement, opt => opt.MapFrom((src, dest) => src.Aerien?.AeroportEmbarquement))
            .ForMember(dest => dest.RouteNationale, opt => opt.MapFrom((src, dest) => src.Routier?.RouteNationale))
            .ForMember(dest => dest.FleuveEmbarquement, opt => opt.MapFrom((src, dest) => src.Fluvial?.FleuveEmbarquement));

        // Mapping des modes de transport
        CreateMap<Maritime, MaritimeDto>();
        CreateMap<Aerien, AerienDto>();
        CreateMap<Routier, RoutierDto>();
        CreateMap<Fluvial, FluvialDto>();
    }
}
```

**Résolveurs Personnalisés pour les Relations Polymorphiques :**
```csharp
// Mapping intelligent selon le type de transport
CreateMap<Commande, CommandeDetailDto>()
    .ForMember(dest => dest.PortEmbarquement, opt => opt.MapFrom((src, dest) => 
        src.Maritime?.PortEmbarquement ?? 
        src.Aerien?.AeroportEmbarquement ?? 
        src.Routier?.RouteNationale ?? 
        src.Fluvial?.FleuveEmbarquement))
    .ForMember(dest => dest.PortDebarquement, opt => opt.MapFrom((src, dest) => 
        src.Maritime?.PortDebarquement ?? 
        src.Aerien?.AeroportDebarquement ?? 
        src.Routier?.RouteNationale ?? 
        src.Fluvial?.FleuveDebarquement));
```

**Exemple de Validateur FluentValidation :**
```csharp
public class CreateCommandeCommandValidator : AbstractValidator<CreateCommandeCommand>
{
    public CreateCommandeCommandValidator()
    {
        RuleFor(x => x.DossierId)
            .NotEmpty()
            .WithMessage("L'ID du dossier est requis");

        RuleFor(x => x.NoFacture)
            .NotEmpty()
            .MaximumLength(250)
            .WithMessage("Le numéro de facture est requis et ne doit pas dépasser 250 caractères");

        RuleFor(x => x.Intitule)
            .NotEmpty()
            .MaximumLength(250)
            .WithMessage("L'intitulé est requis et ne doit pas dépasser 250 caractères");

        RuleFor(x => x.Incoterm)
            .NotEmpty()
            .WithMessage("L'Incoterm est requis");

        RuleFor(x => x.Devise)
            .NotEmpty()
            .WithMessage("La devise est requise");

        RuleFor(x => x.PaysProvenance)
            .NotEmpty()
            .WithMessage("Le pays de provenance est requis");

        RuleFor(x => x.PaysDebarquement)
            .NotEmpty()
            .WithMessage("Le pays de débarquement est requis");

        RuleFor(x => x.PaysDestination)
            .NotEmpty()
            .WithMessage("Le pays de destination est requis");
    }
}
```

## 5. COUCHE INFRASTRUCTURE

### 5.1 Base de Données
- **SGBD** : SQL Server 2022
- **Contexte** : `DossierDbContext` avec Entity Framework Core
- **Migrations** : Gestion automatique des schémas de base de données

**Configuration du DbContext :**
```csharp
public class DossierDbContext : DbContext
{
    public DbSet<Commande> Commandes { get; set; }
    public DbSet<Dossier> Dossiers { get; set; }
    public DbSet<Maritime> Maritimes { get; set; }
    public DbSet<Aerien> Aeriens { get; set; }
    public DbSet<Routier> Routiers { get; set; }
    public DbSet<Fluvial> Fluvials { get; set; }
    public DbSet<LignesCommande> LignesCommandes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuration des types de données pour les champs décimaux
        modelBuilder.Entity<Commande>(entity =>
        {
            entity.Property(e => e.MasseBrute).HasColumnType("decimal(18,5)");
            entity.Property(e => e.MasseNette).HasColumnType("decimal(18,5)");
            entity.Property(e => e.ValeurDevise).HasColumnType("decimal(18,5)");
            entity.Property(e => e.ValeurFCFA).HasColumnType("decimal(18,5)");
            entity.Property(e => e.Volume).HasColumnType("decimal(18,5)");
            
            // Configuration des champs nvarchar
            entity.Property(e => e.NoFacture).HasColumnType("nvarchar(250)");
            entity.Property(e => e.Intitule).HasColumnType("nvarchar(250)");
            entity.Property(e => e.DestinationFinale).HasColumnType("nvarchar(250)");
        });

        // Index unique sur NoDossier
        modelBuilder.Entity<Dossier>()
            .HasIndex(d => d.NoDossier)
            .IsUnique();

        // Configuration des relations polymorphiques
        modelBuilder.Entity<Commande>()
            .HasOne(c => c.Maritime)
            .WithOne(m => m.Commande)
            .HasForeignKey<Maritime>(m => m.CommandeId);

        modelBuilder.Entity<Commande>()
            .HasOne(c => c.Routier)
            .WithOne(t => t.Commande)
            .HasForeignKey<Routier>(t => t.CommandeId);
    }
}
```

**Types de Données SQL Server :**
- **decimal(18,5)** : Pour les valeurs monétaires et quantités (18 chiffres, 5 décimales)
- **nvarchar(250)** : Pour les chaînes de caractères avec support Unicode
- **datetime2(0)** : Pour les dates avec précision à la seconde
- **GUID** : Pour les identifiants uniques

### 5.2 Repositories
- **CommandeRepository** : Accès aux données des commandes
- **DossierRepository** : Accès aux données des dossiers
- **LigneRepository** : Accès aux données des lignes
- **Repositories spécialisés** : Maritime, Aérien, Routier, Fluvial

### 5.3 Migrations
- **20250723125159_FullSchemaUpdate** : Schéma complet initial
- **20250723195008_UpdateLigneCommandeFields** : Mise à jour des champs

**Gestion Automatique des Migrations :**
```csharp
// Dans Program.cs - Application automatique au démarrage
try
{
    using (var scope = app.Services.CreateScope())
    {
        var migrator = services.GetRequiredService<IDatabaseMigrator>();
        migrator.MigrateAsync().GetAwaiter().GetResult();
        Console.WriteLine("Migrations applied successfully.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to apply migrations: {ex.Message}");
    throw; // Arrêter le démarrage si les migrations échouent
}
```

**Structure des Migrations :**
- **FullSchemaUpdate** : Création initiale de toutes les tables
- **UpdateLigneCommandeFields** : Ajout/modification des champs des lignes de commande
- **Rollback** : Support des migrations down pour revenir en arrière
- **Versioning** : Suivi automatique des changements de schéma

## 6. API ET CONTRÔLEURS

### 6.1 Endpoints Principaux

#### 6.1.1 DossierController (`/api/dossiers`)
- `GET /` : Récupération de tous les dossiers
- `GET /{id}` : Récupération d'un dossier par ID
- `GET /numero/{noDossier}` : Récupération par numéro
- `POST /` : Création d'un nouveau dossier
- `PUT /{id}` : Mise à jour d'un dossier
- `DELETE /{id}` : Suppression d'un dossier
- `POST /{id}/soumettre` : Soumission et génération de numéro
- `GET /type/{type}` : Filtrage par type
- `GET /importation` : Dossiers d'importation (périmètre actuel du microservice)

#### 6.1.2 CommandeController (`/api/commandes`)
- Gestion complète des commandes (CRUD)
- Gestion des lignes de commande

#### 6.1.3 LigneCommandeController (`/api/lignes-commande`)
- Gestion des lignes de commande

### 6.2 Configuration CORS
- Politique "AllowAllOrigins" pour le développement
- Support de toutes les méthodes HTTP
- Support de tous les headers

**Configuration CORS dans Program.cs :**
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        policyBuilder =>
        {
            policyBuilder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

// Application de la politique CORS
app.UseCors("AllowAllOrigins");
```

**⚠️ Attention Sécurité :**
- Cette configuration est **UNIQUEMENT pour le développement**
- En production, restreindre les origines autorisées
- Exemple de configuration sécurisée :
```csharp
options.AddPolicy("ProductionPolicy",
    policyBuilder =>
    {
        policyBuilder.WithOrigins("https://guot-portal.com", "https://api.guot.com")
                   .AllowAnyMethod()
                   .AllowAnyHeader()
                   .AllowCredentials();
    });
```

### 6.3 Documentation API
- **Swagger/OpenAPI** activé en mode développement
- Endpoints documentés automatiquement
- Tests d'API via l'interface Swagger

**Configuration Swagger :**
```csharp
// Ajout des services Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuration de l'interface Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

**Accès à la Documentation :**
- **URL Swagger** : `https://localhost:5460/swagger`
- **URL OpenAPI JSON** : `https://localhost:5460/swagger/v1/swagger.json`
- **Tests Interactifs** : Interface web pour tester les endpoints
- **Documentation Automatique** : Basée sur les attributs des contrôleurs et modèles

## 7. CONFIGURATION ET DÉPLOIEMENT

### 7.1 Configuration
- **Environnements** : Development, Production
- **Connection String** : Configuré via `appsettings.json`
- **Logging** : Console, Debug, Configuration

### 7.2 Containerisation
- **Image Docker** : `service-dossier:v1.0.0`
- **Port exposé** : 5460 (externe) → 8080 (interne)
- **Variables d'environnement** : Configuration de la base de données

**Configuration Docker Compose :**
```yaml
services:
  DeclarationImportationService:
    image: service-dossier:v1.0.0
    ports:
      - "5460:8080"  # Port externe:interne
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - DOTNET_CLI_TELEMETRY_OPTOUT=1
      - ASPNETCORE_URLS=http://+:8080
      - ConnectionStrings__DossierConnect=Data Source=guotserver;Database=GUOT_IMPORT;User=sa;Password=!Passw0rd;TrustServerCertificate=True
    depends_on:
      - guotserver
    networks:
      - guotnetwork
    restart: unless-stopped
```

**Variables d'Environnement :**
- **ASPNETCORE_ENVIRONMENT** : Environnement d'exécution
- **ASPNETCORE_URLS** : URL d'écoute du service
- **ConnectionStrings__DossierConnect** : Chaîne de connexion à la base de données
- **DOTNET_CLI_TELEMETRY_OPTOUT** : Désactivation de la télémétrie .NET

### 7.3 Base de Données
- **SQL Server 2022** dans un conteneur séparé
- **Port** : 1420 (externe) → 1433 (interne)
- **Volume persistant** : `sqlvolume`
- **Health Check** : Vérification de la connectivité

**Configuration SQL Server :**
```yaml
guotserver:
  image: mcr.microsoft.com/mssql/server:2022-latest
  environment:
    SA_PASSWORD: "!Passw0rd"
    ACCEPT_EULA: "Y"
    MSSQL_AGENT_ENABLED: "true"
  ports:
    - "1420:1433"  # Port externe:interne SQL Server
  volumes:
    - sqlvolume:/var/opt/mssql
  networks:
    - guotnetwork
  healthcheck:
    test: /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "!Passw0rd" -Q "SELECT 1" || exit 1
    interval: 30s
    timeout: 10s
    retries: 3
    start_period: 30s
  restart: unless-stopped
```

**Caractéristiques de la Base :**
- **Version** : SQL Server 2022 (dernière version stable)
- **Authentification** : SQL Server Authentication avec utilisateur SA
- **Base de Données** : GUOT_IMPORT
- **Volume Persistant** : `sqlvolume` pour la persistance des données
- **Health Check** : Vérification de la connectivité toutes les 30 secondes

### 7.4 Réseau
- **Réseau Docker** : `guotnetwork`
- **Type** : Bridge attachable
- **Communication inter-services** : Via le réseau interne

**Configuration Réseau :**
```yaml
networks:
  guotnetwork:
    driver: bridge
    attachable: true
```

**Architecture Réseau :**
```
┌─────────────────────────────────────────────────────────────┐
│                    HOST MACHINE                             │
│  ┌─────────────────┐    ┌─────────────────┐                │
│  │ Port 5460       │    │ Port 1420       │                │
│  │ (API Service)   │    │ (SQL Server)    │                │
│  └─────────────────┘    └─────────────────┘                │
│           │                       │                         │
│           └───────────────────────┼─────────────────────────┘
│                                   │                         │
│  ┌─────────────────────────────────────────────────────────┐ │
│  │                DOCKER NETWORK                           │ │
│  │              (guotnetwork)                             │ │
│  │  ┌─────────────────┐    ┌─────────────────┐            │ │
│  │  │ Port 8080       │    │ Port 1433       │            │ │
│  │  │ API Service     │◄──►│ SQL Server      │            │ │
│  │  │ Container       │    │ Container       │            │ │
│  │  └─────────────────┘    └─────────────────┘            │ │
│  └─────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

**Avantages de cette Architecture :**
- **Isolation** : Services isolés dans leur propre réseau
- **Communication Sécurisée** : Services communiquent via le réseau interne
- **Port Mapping** : Exposition contrôlée des ports vers l'extérieur
- **Scalabilité** : Facilite l'ajout de nouveaux services

## 8. SÉCURITÉ ET AUTHENTIFICATION

### 8.1 État Actuel
- **Authentification** : Désactivée (commentée dans les contrôleurs)
- **Autorisation** : Non implémentée
- **CORS** : Configuré pour permettre toutes les origines

**Exemple de Code Commenté :**
```csharp
[Route("api/dossiers")]
[ApiController]
//[Authorize]  // ← Authentification désactivée
public class DossierController : ControllerBase
{
    // ... implémentation
}
```

**Risques de Sécurité Actuels :**
- **Accès Public** : Tous les endpoints sont accessibles sans authentification
- **CORS Ouvert** : Toute origine peut accéder à l'API
- **Pas de Rate Limiting** : Risque d'attaques par déni de service
- **Pas de Validation des Tokens** : Impossible de vérifier l'identité des utilisateurs

### 8.2 Recommandations
- Implémenter l'authentification JWT
- Restreindre les politiques CORS en production
- Ajouter la validation des tokens d'autorisation

**Implémentation JWT Recommandée :**
```csharp
// Configuration des services JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

// Configuration de l'autorisation
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy =>
        policy.RequireRole("Admin"));
    
    options.AddPolicy("RequireUserRole", policy =>
        policy.RequireRole("User", "Admin"));
});
```

**Configuration CORS Sécurisée :**
```csharp
// Politique CORS restrictive pour la production
options.AddPolicy("ProductionPolicy",
    policyBuilder =>
    {
        policyBuilder
            .WithOrigins("https://guot-portal.com", "https://admin.guot.com")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .WithExposedHeaders("X-Pagination", "X-Total-Count");
    });
```

**Middleware d'Authentification :**
```csharp
// Dans Program.cs
app.UseAuthentication();
app.UseAuthorization();

// Dans les contrôleurs
[Authorize(Roles = "Admin")]
[Route("api/admin/dossiers")]
public class AdminDossierController : ControllerBase
{
    // Endpoints réservés aux administrateurs
}
```

## 9. TESTS

### 9.1 Structure des Tests
- **Projet de tests** : `DeclarationImportationService.Tests`
- **Tests unitaires** : Services et contrôleurs
- **Frameworks** : xUnit, Moq (recommandé)

**Structure des Tests Implémentés :**
```
DeclarationImportationService.Tests/
├── Services/
│   ├── DossierControllerTests.cs      # Tests du contrôleur dossier
│   ├── DossierNumberGeneratorTests.cs # Tests du générateur de numéros
│   └── DossierServiceTests.cs         # Tests du service dossier
└── UnitTest1.cs                       # Test de base
```

**Exemple de Test Unitaires :**
```csharp
[TestClass]
public class DossierNumberGeneratorTests
{
    private Mock<IDossierRepository> _mockRepository;
    private DossierNumberGenerator _generator;

    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IDossierRepository>();
        _generator = new DossierNumberGenerator(_mockRepository.Object);
    }

    [TestMethod]
    public async Task GenerateDossierNumberAsync_FirstDossier_ReturnsCorrectFormat()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetLastDossierAsync())
            .ReturnsAsync((Dossier)null);

        // Act
        var result = await _generator.GenerateDossierNumberAsync(101);

        // Assert
        Assert.AreEqual("DI-000001-MA", result);
    }

    [TestMethod]
    public async Task GenerateDossierNumberAsync_NextDossier_IncrementsNumber()
    {
        // Arrange
        var lastDossier = new Dossier { NoDossier = "DI-000001-MA" };
        _mockRepository.Setup(r => r.GetLastDossierAsync())
            .ReturnsAsync(lastDossier);

        // Act
        var result = await _generator.GenerateDossierNumberAsync(102);

        // Assert
        Assert.AreEqual("DI-000002-RO", result);
    }
}
```

**Bonnes Pratiques de Test :**
- **Arrange-Act-Assert** : Structure claire des tests
- **Mocking** : Isolation des dépendances externes
- **Tests Asynchrones** : Support des opérations async/await
- **Nommage Explicite** : Noms de tests descriptifs

### 9.2 Tests Implémentés
- `DossierControllerTests` : Tests du contrôleur dossier
- `DossierNumberGeneratorTests` : Tests du générateur de numéros
- `DossierServiceTests` : Tests du service dossier

## 10. MONITORING ET LOGGING

### 10.1 Logging
- **Console** : Pour le développement
- **Debug** : Pour le débogage
- **Configuration** : Via `appsettings.json`

**Configuration du Logging :**
```csharp
// Configuration des providers de logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));

// Configuration dans appsettings.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information",
      "DeclarationImportationService": "Debug"
    },
    "Console": {
      "LogLevel": {
        "Default": "Information"
      }
    }
  }
}
```

**Exemples d'Utilisation du Logging :**
```csharp
public class DossierController : ControllerBase
{
    private readonly ILogger<DossierController> _logger;

    public DossierController(ILogger<DossierController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DossierDto>>> GetAllDossiers()
    {
        _logger.LogInformation("Récupération de tous les dossiers");
        
        try
        {
            var dossiers = await _dossierService.GetAllDossiersAsync();
            _logger.LogInformation("Récupération réussie de {Count} dossiers", dossiers.Count());
            return Ok(dossiers);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des dossiers");
            return StatusCode(500, "Erreur interne du serveur");
        }
    }
}
```

**Niveaux de Log :**
- **Trace** : Informations très détaillées (développement uniquement)
- **Debug** : Informations de débogage
- **Information** : Informations générales sur le fonctionnement
- **Warning** : Avertissements (problèmes non critiques)
- **Error** : Erreurs (problèmes critiques)
- **Critical** : Erreurs critiques (arrêt du service)

### 10.2 Health Checks
- **Base de données** : Vérification de la connectivité SQL Server
- **Intervalle** : 30 secondes
- **Timeout** : 10 secondes
- **Retries** : 3 tentatives

**Configuration des Health Checks :**
```yaml
# Dans docker-compose.yml
healthcheck:
  test: /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "!Passw0rd" -Q "SELECT 1" || exit 1
  interval: 30s      # Vérification toutes les 30 secondes
  timeout: 10s       # Délai maximum d'attente
  retries: 3         # Nombre de tentatives avant échec
  start_period: 30s  # Délai avant la première vérification
```

**Implémentation des Health Checks dans l'API :**
```csharp
// Ajout des services de health check
builder.Services.AddHealthChecks()
    .AddSqlServer(
        connectionString: builder.Configuration.GetConnectionString("DossierConnect"),
        name: "sql_server",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "db", "sql", "sqlserver" });

// Configuration des endpoints de health check
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
    ResultStatusCodes =
    {
        [HealthStatus.Healthy] = StatusCodes.Status200OK,
        [HealthStatus.Degraded] = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
    }
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = _ => true,
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
```

**Endpoints de Health Check :**
- **`/health`** : État général du service
- **`/health/ready`** : Vérification de la disponibilité
- **`/health/live`** : Vérification de la vitalité du processus

**Réponses des Health Checks :**
```json
{
  "status": "Healthy",
  "totalDuration": "00:00:00.0100000",
  "entries": {
    "sql_server": {
      "data": {},
      "duration": "00:00:00.0050000",
      "status": "Healthy",
      "tags": ["db", "sql", "sqlserver"]
    }
  }
}
```

## 11. PERFORMANCES ET OPTIMISATIONS

### 11.1 Optimisations Implémentées
- **Lazy Loading** : Relations Entity Framework
- **Calculs automatiques** : Champs calculés en base de données
- **Indexation** : Clés primaires et étrangères optimisées

**Lazy Loading Entity Framework :**
```csharp
// Dans le modèle Commande
public ICollection<LignesCommande> LignesCommandes { get; set; } = new List<LignesCommande>();

// Les relations sont chargées à la demande
var commande = await _context.Commandes.FindAsync(id);
// LignesCommandes n'est pas encore chargé

var lignes = commande.LignesCommandes; // Chargement automatique ici
```

**Champs Calculés en Base de Données :**
```csharp
// Champs calculés automatiquement par SQL Server
[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
public decimal? MasseBrute { get; set; }

[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
public decimal? MasseNette { get; set; }

[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
public decimal? ValeurDevise { get; set; }

// Ces champs sont calculés par des triggers ou des computed columns SQL
```

**Indexation Optimisée :**
```csharp
// Dans DossierDbContext
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Index unique sur NoDossier pour les recherches rapides
    modelBuilder.Entity<Dossier>()
        .HasIndex(d => d.NoDossier)
        .IsUnique();

    // Index sur DossierId pour les jointures
    modelBuilder.Entity<Commande>()
        .HasIndex(d => d.DossierId);

    // Index sur les champs de recherche fréquents
    modelBuilder.Entity<Commande>()
        .HasIndex(c => c.NoFacture);
}
```

**Types de Données Optimisés :**
```csharp
// Utilisation de types précis pour les performances
entity.Property(e => e.MasseBrute).HasColumnType("decimal(18,5)");
entity.Property(e => e.ValeurDevise).HasColumnType("decimal(18,5)");
entity.Property(e => e.NoFacture).HasColumnType("nvarchar(250)");
entity.Property(e => e.DateDebut).HasColumnType("datetime2(0)");
```

### 11.2 Recommandations
- Implémenter le caching Redis
- Ajouter la pagination pour les listes volumineuses
- Optimiser les requêtes avec des projections DTO

**Implémentation du Caching Redis :**
```csharp
// Configuration des services Redis
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "GuotDossier_";
});

// Service de cache avec Redis
public class DossierCacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<DossierCacheService> _logger;

    public async Task<DossierDto?> GetDossierFromCacheAsync(Guid id)
    {
        var cacheKey = $"dossier:{id}";
        var cachedData = await _cache.GetStringAsync(cacheKey);
        
        if (cachedData != null)
        {
            return JsonSerializer.Deserialize<DossierDto>(cachedData);
        }
        
        return null;
    }

    public async Task SetDossierInCacheAsync(Guid id, DossierDto dossier, TimeSpan expiration)
    {
        var cacheKey = $"dossier:{id}";
        var data = JsonSerializer.Serialize(dossier);
        await _cache.SetStringAsync(cacheKey, data, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration
        });
    }
}
```

**Pagination des Résultats :**
```csharp
// DTO de pagination
public class PaginatedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}

// Endpoint avec pagination
[HttpGet]
public async Task<ActionResult<PaginatedResult<DossierDto>>> GetDossiers(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 20)
{
    var result = await _dossierService.GetDossiersPaginatedAsync(pageNumber, pageSize);
    
    Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(new
    {
        result.PageNumber,
        result.PageSize,
        result.TotalCount,
        result.TotalPages
    }));
    
    return Ok(result);
}
```

**Optimisation des Requêtes avec Projections :**
```csharp
// Requête optimisée avec projection
public async Task<IEnumerable<DossierSummaryDto>> GetDossiersSummaryAsync()
{
    return await _context.Dossiers
        .Select(d => new DossierSummaryDto
        {
            ID = d.ID,
            NoDossier = d.NoDossier,
            Type = d.Type,
            Etat = d.Etat,
            DateDebut = d.DateDebut,
            ImportateurNom = d.ImportateurNom,
            ExportateurNom = d.ExportateurNom
        })
        .ToListAsync();
}

// DTO de résumé pour éviter de charger toutes les données
public class DossierSummaryDto
{
    public Guid ID { get; set; }
    public string? NoDossier { get; set; }
    public string? Type { get; set; }
    public int Etat { get; set; }
    public DateTime? DateDebut { get; set; }
    public string? ImportateurNom { get; set; }
    public string? ExportateurNom { get; set; }
}
```

## 12. MAINTENANCE ET ÉVOLUTION

### 12.1 Gestion des Migrations
- **Migrations automatiques** au démarrage de l'application
- **Rollback** : Support des migrations down
- **Versioning** : Suivi des changements de schéma

**Migrations Automatiques au Démarrage :**
```csharp
// Dans Program.cs - Application automatique des migrations
try
{
    using (var scope = app.Services.CreateScope())
    {
        Console.WriteLine("Attempting to resolve IDatabaseMigrator...");
        var services = scope.ServiceProvider;
        
        // Vérification des services enregistrés
        foreach (var service in services.GetService<IEnumerable<ServiceDescriptor>>())
        {
            Console.WriteLine($"Registered service: {service.ServiceType.FullName}");
        }
        
        var migrator = services.GetRequiredService<IDatabaseMigrator>();
        Console.WriteLine("Successfully resolved IDatabaseMigrator.");
        
        // Application des migrations
        migrator.MigrateAsync().GetAwaiter().GetResult();
        Debug.WriteLine("Migrations applied successfully.");
        Console.WriteLine("Migrations applied successfully.");
    }
}
catch (Exception ex)
{
    Debug.WriteLine($"Failed to apply migrations: {ex.Message}");
    Console.WriteLine($"Failed to apply migrations: {ex.Message}");
    throw; // Arrêter le démarrage si les migrations échouent
}
```

**Structure des Migrations Existantes :**
```
Migrations/
├── 20250723125159_FullSchemaUpdate.cs           # Schéma initial complet
├── 20250723125159_FullSchemaUpdate.Designer.cs  # Métadonnées de migration
├── 20250723195008_UpdateLigneCommandeFields.cs  # Mise à jour des lignes
├── 20250723195008_UpdateLigneCommandeFields.Designer.cs
└── DossierDbContextModelSnapshot.cs              # Snapshot du modèle actuel
```

**Commandes de Migration :**
```bash
# Créer une nouvelle migration
dotnet ef migrations add NomDeLaMigration

# Appliquer les migrations
dotnet ef database update

# Revenir à une migration spécifique
dotnet ef database update NomDeLaMigration

# Supprimer la dernière migration
dotnet ef migrations remove

# Générer le script SQL des migrations
dotnet ef migrations script
```

**Rollback et Versioning :**
- **Rollback** : Possibilité de revenir à une version précédente
- **Versioning** : Chaque migration a un timestamp unique
- **Snapshots** : État du modèle capturé à chaque migration
- **Historique** : Suivi complet des changements de schéma

### 12.2 Évolutivité
- **Architecture modulaire** : Facilite l'ajout de nouvelles fonctionnalités
- **Pattern Repository** : Abstraction de la couche données
- **Interface segregation** : Dépendances faiblement couplées

**Architecture Modulaire avec Clean Architecture :**
```csharp
// Séparation claire des responsabilités
public interface IDossierRepository
{
    Task<Dossier?> GetByIdAsync(Guid id);
    Task<Dossier?> GetByNoAsync(string noDossier);
    Task<IEnumerable<Dossier>> GetAllAsync();
    Task<Dossier> CreateAsync(Dossier dossier);
    Task<Dossier> UpdateAsync(Dossier dossier);
    Task DeleteAsync(Guid id);
}

// Implémentation concrète
public class DossierRepository : IDossierRepository
{
    private readonly DossierDbContext _context;
    
    public DossierRepository(DossierDbContext context)
    {
        _context = context;
    }
    
    // Implémentation des méthodes...
}
```

**Pattern Repository avec Abstraction :**
```csharp
// Interface générique pour les opérations CRUD
public interface IRepository<T> where T : BaseModel
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> CreateAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
}

// Repository spécialisé pour Dossier
public interface IDossierRepository : IRepository<Dossier>
{
    Task<Dossier?> GetByNoAsync(string noDossier);
    Task<Dossier?> GetLastDossierAsync();
    Task<IEnumerable<Dossier>> GetByTypeAsync(TypeDossier type);
}

// Implémentation avec Entity Framework
public class DossierRepository : IDossierRepository
{
    private readonly DossierDbContext _context;
    
    public DossierRepository(DossierDbContext context)
    {
        _context = context;
    }
    
    public async Task<Dossier?> GetByNoAsync(string noDossier)
    {
        return await _context.Dossiers
            .FirstOrDefaultAsync(d => d.NoDossier == noDossier);
    }
}
```

**Interface Segregation et Dépendances Faibles :**
```csharp
// Injection de dépendances dans Program.cs
builder.Services.AddScoped<IDossierRepository, DossierRepository>();
builder.Services.AddScoped<ICommandeRepository, CommandeRepository>();
builder.Services.AddScoped<ILigneRepository, LigneRepository>();

// Services utilisent les interfaces, pas les implémentations
public class DossierService : IDossierService
{
    private readonly IDossierRepository _repository;
    private readonly IMapper _mapper;
    
    public DossierService(IDossierRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    
    // Implémentation des méthodes...
}
```

**Facilité d'Ajout de Nouvelles Fonctionnalités :**
- **Nouveau Mode de Transport** : Ajouter une nouvelle entité et repository
- **Nouveau Type de Dossier** : Étendre l'enum et la logique métier
- **Nouvelle Validation** : Ajouter des validateurs FluentValidation
- **Nouveau Endpoint** : Créer un nouveau contrôleur ou étendre l'existant

## 13. ROADMAP ET AMÉLIORATIONS

### 13.1 Court Terme
- Implémenter l'authentification et l'autorisation
- Ajouter la validation des données côté client
- Implémenter la gestion des erreurs globale

### 13.2 Moyen Terme
- Ajouter le support des notifications (SignalR)
- Implémenter un système de workflow pour les dossiers
- Ajouter l'audit des modifications

### 13.3 Long Terme
- Migration vers une architecture microservices complète
- Implémentation de l'event sourcing
- Support multi-tenant

## 14. CONCLUSION

Le microservice **DeclarationImportationService** représente une solution robuste et évolutive pour la gestion des dossiers d'importation. Son architecture Clean Architecture avec CQRS, combinée à une infrastructure Docker moderne, en fait un composant fiable et maintenable du système GUOT.

La séparation claire des responsabilités, l'utilisation de patterns éprouvés et la documentation complète facilitent le développement, la maintenance et l'évolution future du service.

---

**Document généré le** : $(Get-Date -Format "dd/MM/yyyy HH:mm")
**Version** : 1.0
**Responsable** : Équipe de développement GUOT

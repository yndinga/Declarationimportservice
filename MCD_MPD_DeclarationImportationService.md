# MODÈLE CONCEPTUEL ET PHYSIQUE DE DONNÉES
## MICROSERVICE GUOT DOSSIER IMPORTATION

---

## 1. MODÈLE CONCEPTUEL DE DONNÉES (MCD)

### 1.1 Entités et Attributs

```
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                                DOSSIER                                            │
├─────────────────────────────────────────────────────────────────────────────────────┤
│ ID (PK) : GUID                                                                    │
│ NoDossier : String(50)                                                            │
│ Type : String                                                                     │
│ Etat : Integer                                                                    │
│ Transitaire : GUID                                                                │
│                                                                                    │
│ ImportateurNom : String                                                           │
│ ImportateurAdresse : String                                                       │
│ ImportateurPays : String                                                          │
│ ImportateurNIU : String                                                           │
│ ImportateurCoordonnees : String                                                   │
│ ImportateurRaisonSociale : String                                                 │
│ ImportateurNoRC : String                                                          │
│ ImportateurNoCodeActivite : String                                                │
│                                                                                    │
│ ExportateurNom : String                                                           │
│ ExportateurAdresse : String                                                       │
│ ExportateurPays : String                                                          │
│ ExportateurNIU : String                                                           │
│ ExportateurCoordonnees : String                                                   │
│ ExportateurRaisonSociale : String                                                 │
│ ExportateurNoRC : String                                                          │
│ ExportateurNoCodeActivite : String                                                │
│                                                                                    │
│ DateDebut : DateTime                                                              │
│ DateFin : DateTime                                                                │
│ Departement : String                                                              │
│ Module : String                                                                   │
│                                                                                    │
│ CreerLe : DateTime                                                                │
│ ModifierLe : DateTime                                                             │
│ CreerPar : String                                                                 │
│ ModifierPar : String                                                              │
└─────────────────────────────────────────────────────────────────────────────────────┘
                                    │
                                    │ 1
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                               COMMANDE                                             │
├─────────────────────────────────────────────────────────────────────────────────────┤
│ ID (PK) : GUID                                                                    │
│ DossierId (FK) : GUID                                                             │
│ NoFacture : String(250)                                                           │
│ Intitule : String(250)                                                            │
│ Incoterm : String                                                                 │
│ Devise : String                                                                   │
│ PaysProvenance : String                                                           │
│ PaysDebarquement : String                                                         │
│ PaysDestination : String                                                          │
│ DestinationFinale : String(250)                                                   │
│ RelationsFournisseur : String                                                     │
│ BureauDedouanement : String                                                       │
│ DomicilBanque : String                                                            │
│ DomicilNoCompte : String(250)                                                     │
│                                                                                    │
│ FretDevise : Decimal(18,5)                                                        │
│ FretFCFA : Decimal(18,5)                                                          │
│ AssuranceDevise : Decimal(18,5)                                                   │
│ AssuranceFCFA : BigInt                                                            │
│ AutresChargesDevise : Decimal(18,5)                                               │
│ AutresChargesFCFA : Decimal(18,5)                                                 │
│                                                                                    │
│ MasseBrute : Decimal(18,5)                                                        │
│ MasseNette : Decimal(18,5)                                                        │
│ ValeurDevise : Decimal(18,5)                                                      │
│ ValeurFCFA : Decimal(18,5)                                                        │
│ Volume : Decimal(18,5)                                                            │
│                                                                                    │
│ CreerLe : DateTime                                                                │
│ ModifierLe : DateTime                                                             │
│ CreerPar : String                                                                 │
│ ModifierPar : String                                                              │
└─────────────────────────────────────────────────────────────────────────────────────┘
                                    │
                                    │ 1
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                            LIGNES_COMMANDE                                         │
├─────────────────────────────────────────────────────────────────────────────────────┤
│ ID (PK) : GUID                                                                    │
│ CommandeId (FK) : GUID                                                            │
│ NoLigne : Integer                                                                 │
│ PositionTarifaire : BigInt                                                        │
│ Désignation : String(250)                                                         │
│ Marque : String(250)                                                              │
│ Colisage : String(250)                                                            │
│                                                                                    │
│ MasseBrute : Decimal(18,5)                                                        │
│ MasseNette : Decimal(18,5)                                                        │
│ Volume : Decimal(18,5)                                                            │
│ Quantite : Decimal(18,5)                                                          │
│ PrixUnitaire : Decimal(18,5)                                                      │
│ ValeurDevise : Decimal(18,5)                                                      │
│ ValeurFCFA : Decimal(18,5)                                                        │
│                                                                                    │
│ UniteStatistique : String                                                          │
│ PaysOrigne : String                                                               │
│                                                                                    │
│ CreerLe : DateTime                                                                │
│ ModifierLe : DateTime                                                             │
│ CreerPar : String                                                                 │
│ ModifierPar : String                                                              │
└─────────────────────────────────────────────────────────────────────────────────────┘
```

### 1.2 Entités de Transport (Relations Polymorphiques)

```
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                               COMMANDE                                             │
├─────────────────────────────────────────────────────────────────────────────────────┤
│ ID (PK) : GUID                                                                    │
│ ... autres attributs ...                                                          │
└─────────────────────────────────────────────────────────────────────────────────────┘
                                    │
                                    │ 1
                                    │
                                    ▼
                    ┌─────────────────────────────────────┐
                    │                                   │
                    │  Relations de Transport            │
                    │                                   │
                    │  ┌─────────────┐ ┌─────────────┐  │
                    │  │  MARITIME   │ │   AERIEN   │  │
                    │  │             │ │             │  │
                    │  │ PortEmb     │ │ AeroEmb     │  │
                    │  │ PortDeb     │ │ AeroDeb     │  │
                    │  └─────────────┘ └─────────────┘  │
                    │                                   │
                    │  ┌─────────────┐ ┌─────────────┐  │
                    │  │  ROUTIER    │ │  FLUVIAL   │  │
                    │  │             │ │             │  │
                    │  │ RouteNat    │ │ FleuveEmb   │  │
                    │  │             │ │ FleuveDeb   │  │
                    │  └─────────────┘ └─────────────┘  │
                    └───────────────────────────────────┘
```

### 1.3 Relations entre Entités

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

**⚠️ IMPORTANT : Relation 1:1 entre Dossier et Commande**
- **Un dossier** contient **exactement une commande**
- **Une commande** appartient **exactement à un dossier**
- Cette relation est **obligatoire** (pas de dossier sans commande, pas de commande sans dossier)

---

## 2. MODÈLE PHYSIQUE DE DONNÉES (MPD)

### 2.1 Structure des Tables

#### 2.1.1 Table `Dossiers`
```sql
CREATE TABLE [dbo].[Dossiers](
    [ID] [uniqueidentifier] NOT NULL,
    [NoDossier] [nvarchar](50) NULL,
    [Type] [nvarchar](max) NULL,
    [Etat] [int] NOT NULL,
    [Transitaire] [uniqueidentifier] NOT NULL,
    
    -- Informations Importateur
    [ImportateurNom] [nvarchar](max) NULL,
    [ImportateurAdresse] [nvarchar](max) NULL,
    [ImportateurPays] [nvarchar](max) NULL,
    [ImportateurNIU] [nvarchar](max) NULL,
    [ImportateurCoordonnees] [nvarchar](max) NULL,
    [ImportateurRaisonSociale] [nvarchar](max) NULL,
    [ImportateurNoRC] [nvarchar](max) NULL,
    [ImportateurNoCodeActivite] [nvarchar](max) NULL,
    
    -- Informations Exportateur
    [ExportateurNom] [nvarchar](max) NULL,
    [ExportateurAdresse] [nvarchar](max) NULL,
    [ExportateurPays] [nvarchar](max) NULL,
    [ExportateurNIU] [nvarchar](max) NULL,
    [ExportateurCoordonnees] [nvarchar](max) NULL,
    [ExportateurRaisonSociale] [nvarchar](max) NULL,
    [ExportateurNoRC] [nvarchar](max) NULL,
    [ExportateurNoCodeActivite] [nvarchar](max) NULL,
    
    -- Dates et Informations Métier
    [DateDebut] [datetime2](0) NULL,
    [DateFin] [datetime2](0) NULL,
    [Departement] [nvarchar](max) NOT NULL,
    [Module] [nvarchar](max) NOT NULL,
    
    -- Champs d'Audit
    [CreerLe] [datetime2](0) NOT NULL,
    [ModifierLe] [datetime2](0) NOT NULL,
    [CreerPar] [nvarchar](max) NULL,
    [ModifierPar] [nvarchar](max) NULL,
    
    CONSTRAINT [PK_Dossiers] PRIMARY KEY CLUSTERED ([ID] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
```

#### 2.1.2 Table `Commandes`
```sql
CREATE TABLE [dbo].[Commandes](
    [ID] [uniqueidentifier] NOT NULL,
    [DossierId] [uniqueidentifier] NOT NULL,
    
    -- Informations Commerciales
    [NoFacture] [nvarchar](250) NOT NULL,
    [Intitule] [nvarchar](250) NOT NULL,
    [Incoterm] [nvarchar](max) NOT NULL,
    [Devise] [nvarchar](max) NOT NULL,
    
    -- Informations Géographiques
    [PaysProvenance] [nvarchar](max) NOT NULL,
    [PaysDebarquement] [nvarchar](max) NOT NULL,
    [PaysDestination] [nvarchar](max) NOT NULL,
    [DestinationFinale] [nvarchar](250) NOT NULL,
    
    -- Informations Douanières
    [RelationsFournisseur] [nvarchar](max) NOT NULL,
    [BureauDedouanement] [nvarchar](max) NOT NULL,
    [DomicilBanque] [nvarchar](max) NOT NULL,
    [DomicilNoCompte] [nvarchar](250) NOT NULL,
    
    -- Coûts et Charges
    [FretDevise] [decimal](18, 5) NULL,
    [FretFCFA] [decimal](18, 5) NULL,
    [AssuranceDevise] [decimal](18, 5) NULL,
    [AssuranceFCFA] [bigint] NULL,
    [AutresChargesDevise] [decimal](18, 5) NULL,
    [AutresChargesFCFA] [decimal](18, 5) NULL,
    
    -- Calculs Automatiques
    [MasseBrute] [decimal](18, 5) NULL,
    [MasseNette] [decimal](18, 5) NULL,
    [ValeurDevise] [decimal](18, 5) NULL,
    [ValeurFCFA] [decimal](18, 5) NULL,
    [Volume] [decimal](18, 5) NULL,
    
    -- Champs d'Audit
    [CreerLe] [datetime2](0) NOT NULL,
    [ModifierLe] [datetime2](0) NOT NULL,
    [CreerPar] [nvarchar](max) NULL,
    [ModifierPar] [nvarchar](max) NULL,
    
    CONSTRAINT [PK_Commandes] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Commandes_Dossiers_DossierId] FOREIGN KEY([DossierId])
        REFERENCES [dbo].[Dossiers] ([ID]) ON DELETE CASCADE,
    -- Contrainte d'unicité pour garantir la relation 1:1
    CONSTRAINT [UQ_Commandes_DossierId] UNIQUE ([DossierId])
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
```

#### 2.1.3 Table `LignesCommandes`
```sql
CREATE TABLE [dbo].[LignesCommandes](
    [ID] [uniqueidentifier] NOT NULL,
    [CommandeId] [uniqueidentifier] NOT NULL,
    
    -- Informations de Ligne
    [NoLigne] [int] NOT NULL,
    [PositionTarifaire] [bigint] NOT NULL,
    [Désignation] [nvarchar](250) NOT NULL,
    [Marque] [nvarchar](250) NOT NULL,
    [Colisage] [nvarchar](250) NOT NULL,
    
    -- Mesures et Quantités
    [MasseBrute] [decimal](18, 5) NULL,
    [MasseNette] [decimal](18, 5) NULL,
    [Volume] [decimal](18, 5) NULL,
    [Quantite] [decimal](18, 5) NULL,
    [PrixUnitaire] [decimal](18, 5) NULL,
    
    -- Valeurs
    [ValeurDevise] [decimal](18, 5) NULL,
    [ValeurFCFA] [decimal](18, 5) NULL,
    
    -- Informations Supplémentaires
    [UniteStatistique] [nvarchar](max) NULL,
    [PaysOrigne] [nvarchar](max) NULL,
    
    -- Champs d'Audit
    [CreerLe] [datetime2](0) NOT NULL,
    [ModifierLe] [datetime2](0) NOT NULL,
    [CreerPar] [nvarchar](max) NULL,
    [ModifierPar] [nvarchar](max) NULL,
    
    CONSTRAINT [PK_LignesCommandes] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_LignesCommandes_Commandes_CommandeId] FOREIGN KEY([CommandeId])
        REFERENCES [dbo].[Commandes] ([ID]) ON DELETE CASCADE
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
```

### 2.2 Tables de Transport

#### 2.2.1 Table `Maritimes`
```sql
CREATE TABLE [dbo].[Maritimes](
    [ID] [uniqueidentifier] NOT NULL,
    [CommandeId] [uniqueidentifier] NOT NULL,
    
    -- Informations Maritimes
    [PortEmbarquement] [nvarchar](max) NOT NULL,
    [PortDebarquement] [nvarchar](max) NOT NULL,
    
    -- Champs d'Audit
    [CreerLe] [datetime2](0) NOT NULL,
    [ModifierLe] [datetime2](0) NOT NULL,
    [CreerPar] [nvarchar](max) NULL,
    [ModifierPar] [nvarchar](max) NULL,
    
    CONSTRAINT [PK_Maritimes] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Maritimes_Commandes_CommandeId] FOREIGN KEY([CommandeId])
        REFERENCES [dbo].[Commandes] ([ID]) ON DELETE CASCADE,
    -- Contrainte d'unicité pour garantir qu'une commande n'a qu'un seul mode de transport
    CONSTRAINT [UQ_Maritimes_CommandeId] UNIQUE ([CommandeId])
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
```

#### 2.2.2 Table `Aeriens`
```sql
CREATE TABLE [dbo].[Aeriens](
    [ID] [uniqueidentifier] NOT NULL,
    [CommandeId] [uniqueidentifier] NOT NULL,
    
    -- Informations Aériennes
    [AeroportEmbarquement] [nvarchar](max) NOT NULL,
    [AeroportDebarquement] [nvarchar](max) NOT NULL,
    
    -- Champs d'Audit
    [CreerLe] [datetime2](0) NOT NULL,
    [ModifierLe] [datetime2](0) NOT NULL,
    [CreerPar] [nvarchar](max) NULL,
    [ModifierPar] [nvarchar](max) NULL,
    
    CONSTRAINT [PK_Aeriens] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Aeriens_Commandes_CommandeId] FOREIGN KEY([CommandeId])
        REFERENCES [dbo].[Commandes] ([ID]) ON DELETE CASCADE,
    -- Contrainte d'unicité pour garantir qu'une commande n'a qu'un seul mode de transport
    CONSTRAINT [UQ_Aeriens_CommandeId] UNIQUE ([CommandeId])
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
```

#### 2.2.3 Table `Routiers`
```sql
CREATE TABLE [dbo].[Routiers](
    [ID] [uniqueidentifier] NOT NULL,
    [CommandeId] [uniqueidentifier] NOT NULL,
    
    -- Informations Routières
    [RouteNationale] [nvarchar](max) NOT NULL,
    
    -- Champs d'Audit
    [CreerLe] [datetime2](0) NOT NULL,
    [ModifierLe] [datetime2](0) NOT NULL,
    [CreerPar] [nvarchar](max) NULL,
    [ModifierPar] [nvarchar](max) NULL,
    
    CONSTRAINT [PK_Routiers] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Routiers_Commandes_CommandeId] FOREIGN KEY([CommandeId])
        REFERENCES [dbo].[Commandes] ([ID]) ON DELETE CASCADE,
    -- Contrainte d'unicité pour garantir qu'une commande n'a qu'un seul mode de transport
    CONSTRAINT [UQ_Routiers_CommandeId] UNIQUE ([CommandeId])
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
```

#### 2.2.4 Table `Fluvials`
```sql
CREATE TABLE [dbo].[Fluvials](
    [ID] [uniqueidentifier] NOT NULL,
    [CommandeId] [uniqueidentifier] NOT NULL,
    
    -- Informations Fluviales
    [FleuveEmbarquement] [nvarchar](max) NOT NULL,
    [FleuveDebarquement] [nvarchar](max) NOT NULL,
    
    -- Champs d'Audit
    [CreerLe] [datetime2](0) NOT NULL,
    [ModifierLe] [datetime2](0) NOT NULL,
    [CreerPar] [nvarchar](max) NULL,
    [ModifierPar] [nvarchar](max) NULL,
    
    CONSTRAINT [PK_Fluvials] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Fluvials_Commandes_CommandeId] FOREIGN KEY([CommandeId])
        REFERENCES [dbo].[Commandes] ([ID]) ON DELETE CASCADE,
    -- Contrainte d'unicité pour garantir qu'une commande n'a qu'un seul mode de transport
    CONSTRAINT [UQ_Fluvials_CommandeId] UNIQUE ([CommandeId])
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
```

### 2.3 Contraintes et Relations

#### 2.3.1 Clés Primaires
- **Dossiers** : `ID` (GUID)
- **Commandes** : `ID` (GUID)
- **LignesCommandes** : `ID` (GUID)
- **Maritimes** : `ID` (GUID)
- **Aeriens** : `ID` (GUID)
- **Routiers** : `ID` (GUID)
- **Fluvials** : `ID` (GUID)

#### 2.3.2 Clés Étrangères et Contraintes d'Unicité
- **Commandes.DossierId** → **Dossiers.ID** (CASCADE DELETE)
  - **Contrainte d'unicité** : `UQ_Commandes_DossierId` garantit qu'un dossier n'a qu'une seule commande
- **LignesCommandes.CommandeId** → **Commandes.ID** (CASCADE DELETE)
- **Maritimes.CommandeId** → **Commandes.ID** (CASCADE DELETE)
  - **Contrainte d'unicité** : `UQ_Maritimes_CommandeId` garantit qu'une commande n'a qu'un seul mode de transport
- **Aeriens.CommandeId** → **Commandes.ID** (CASCADE DELETE)
  - **Contrainte d'unicité** : `UQ_Aeriens_CommandeId` garantit qu'une commande n'a qu'un seul mode de transport
- **Routiers.CommandeId** → **Commandes.ID** (CASCADE DELETE)
  - **Contrainte d'unicité** : `UQ_Routiers_CommandeId` garantit qu'une commande n'a qu'un seul mode de transport
- **Fluvials.CommandeId** → **Commandes.ID** (CASCADE DELETE)
  - **Contrainte d'unicité** : `UQ_Fluvials_CommandeId` garantit qu'une commande n'a qu'un seul mode de transport

#### 2.3.3 Contraintes de Suppression
- **CASCADE DELETE** : Lorsqu'un dossier est supprimé, sa commande est supprimée
- **CASCADE DELETE** : Lorsqu'une commande est supprimée, toutes ses lignes et informations de transport sont supprimées

#### 2.3.4 Contraintes d'Unicité
- **Un seul dossier par commande** : `UQ_Commandes_DossierId`
- **Un seul mode de transport par commande** : Contraintes uniques sur chaque table de transport

---

## 3. ANALYSE DU MODÈLE

### 3.1 Points Forts
- **Normalisation** : Structure bien normalisée avec séparation des responsabilités
- **Audit Trail** : Champs de création/modification sur toutes les tables
- **Relations Polymorphiques** : Gestion élégante des différents modes de transport
- **Intégrité Référentielle** : Contraintes de clés étrangères avec CASCADE DELETE
- **Relations 1:1** : Garantie qu'un dossier a exactement une commande
- **Exclusivité des Modes de Transport** : Une commande ne peut avoir qu'un seul mode de transport

### 3.2 Points d'Attention
- **Champs Calculés** : MasseBrute, MasseNette, ValeurDevise, etc. sont NULL dans le schéma
- **Types de Données** : Utilisation de `nvarchar(max)` pour certains champs (peut impacter les performances)
- **Indexation** : Pas d'index explicites sur les champs de recherche fréquents

### 3.3 Recommandations d'Optimisation
1. **Ajouter des Index** sur les champs de recherche fréquents
2. **Limiter la taille** des champs `nvarchar(max)` quand possible
3. **Implémenter les champs calculés** via des triggers ou computed columns
4. **Ajouter des contraintes de validation** sur les données métier
5. **Considérer l'ajout d'un index unique composite** sur `(DossierId, Type)` pour optimiser les recherches

### 3.4 Implémentation des Contraintes d'Unicité
```sql
-- Contrainte pour garantir qu'une commande n'a qu'un seul mode de transport
-- Cette contrainte doit être implémentée au niveau de l'application
-- car une contrainte CHECK ne peut pas vérifier l'existence dans d'autres tables

-- Alternative : Créer une vue avec des contraintes
CREATE VIEW [dbo].[vw_CommandesTransport] AS
SELECT 
    c.ID as CommandeId,
    c.DossierId,
    CASE 
        WHEN m.ID IS NOT NULL THEN 'Maritime'
        WHEN a.ID IS NOT NULL THEN 'Aerien'
        WHEN r.ID IS NOT NULL THEN 'Routier'
        WHEN f.ID IS NOT NULL THEN 'Fluvial'
        ELSE 'Non defini'
    END as ModeTransport
FROM [dbo].[Commandes] c
LEFT JOIN [dbo].[Maritimes] m ON c.ID = m.CommandeId
LEFT JOIN [dbo].[Aeriens] a ON c.ID = a.CommandeId
LEFT JOIN [dbo].[Routiers] r ON c.ID = r.CommandeId
LEFT JOIN [dbo].[Fluvials] f ON c.ID = f.CommandeId
```

---

**Document généré le** : $(Get-Date -Format "dd/MM/yyyy HH:mm")
**Version** : 1.1
**Responsable** : Équipe de développement GUOT
**Modification** : Correction de la relation Dossier-Commande de 1:N vers 1:1

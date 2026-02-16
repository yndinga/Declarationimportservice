# DIAGRAMMES UML - MICROSERVICE GUOT DOSSIER IMPORTATION

---

## 1. DIAGRAMME DE CLASSE

### 1.1 Modèle de Domaine Principal

```mermaid
classDiagram
    class BaseModel {
        <<abstract>>
        +DateTime CreerLe
        +DateTime ModifierLe
        +string CreerPar
        +string ModifierPar
    }

    class Dossier {
        +Guid ID
        +string NoDossier
        +string Type
        +int Etat
        +Guid Transitaire
        +string ImportateurNom
        +string ImportateurAdresse
        +string ImportateurPays
        +string ImportateurNIU
        +string ImportateurCoordonnees
        +string ImportateurRaisonSociale
        +string ImportateurNoRC
        +string ImportateurNoCodeActivite
        +string ExportateurNom
        +string ExportateurAdresse
        +string ExportateurPays
        +string ExportateurNIU
        +string ExportateurCoordonnees
        +string ExportateurRaisonSociale
        +string ExportateurNoRC
        +string ExportateurNoCodeActivite
        +DateTime DateDebut
        +DateTime DateFin
        +string Departement
        +string Module
        +Commande Commande
    }

    class Commande {
        +Guid ID
        +Guid DossierId
        +string NoFacture
        +string Intitule
        +string Incoterm
        +string Devise
        +string PaysProvenance
        +string PaysDebarquement
        +string PaysDestination
        +string DestinationFinale
        +string RelationsFournisseur
        +string BureauDedouanement
        +string DomicilBanque
        +string DomicilNoCompte
        +decimal FretDevise
        +decimal FretFCFA
        +decimal AssuranceDevise
        +long AssuranceFCFA
        +decimal AutresChargesDevise
        +decimal AutresChargesFCFA
        +decimal MasseBrute
        +decimal MasseNette
        +decimal ValeurDevise
        +decimal ValeurFCFA
        +decimal Volume
        +Dossier Dossier
        +ICollection~LignesCommande~ LignesCommandes
        +Maritime Maritime
        +Aerien Aerien
        +Routier Routier
        +Fluvial Fluvial
    }

    class LignesCommande {
        +Guid ID
        +Guid CommandeId
        +int NoLigne
        +long PositionTarifaire
        +string Désignation
        +string Marque
        +string Colisage
        +decimal MasseBrute
        +decimal MasseNette
        +decimal Volume
        +decimal Quantite
        +decimal PrixUnitaire
        +decimal ValeurDevise
        +decimal ValeurFCFA
        +string UniteStatistique
        +string PaysOrigne
        +Commande Commande
    }

    class Maritime {
        +Guid ID
        +Guid CommandeId
        +string PortEmbarquement
        +string PortDebarquement
        +Commande Commande
    }

    class Aerien {
        +Guid ID
        +Guid CommandeId
        +string AeroportEmbarquement
        +string AeroportDebarquement
        +Commande Commande
    }

    class Routier {
        +Guid ID
        +Guid CommandeId
        +string RouteNationale
        +Commande Commande
    }

    class Fluvial {
        +Guid ID
        +Guid CommandeId
        +string FleuveEmbarquement
        +string FleuveDebarquement
        +Commande Commande
    }

    %% Relations
    BaseModel <|-- Dossier
    BaseModel <|-- Commande
    BaseModel <|-- LignesCommande
    BaseModel <|-- Maritime
    BaseModel <|-- Aerien
    BaseModel <|-- Routier
    BaseModel <|-- Fluvial

    Dossier ||--|| Commande : "1:1"
    Commande ||--o{ LignesCommande : "1:N"
    Commande ||--o| Maritime : "1:0..1"
    Commande ||--o| Aerien : "1:0..1"
    Commande ||--o| Routier : "1:0..1"
    Commande ||--o| Fluvial : "1:0..1"
```

### 1.2 Modèle de Services et Controllers

```mermaid
classDiagram
    class DossierController {
        -IDossierService _dossierService
        -ILogger _logger
        +GetAllDossiers()
        +GetDossierById(Guid id)
        +GetDossierByNo(string noDossier)
        +CreateDossier(CreateDossierDto dto)
        +UpdateDossier(Guid id, UpdateDossierDto dto)
        +DeleteDossier(Guid id)
        +SoumettreDossier(Guid id)
    }

    class CommandeController {
        -ICommandeService _commandeService
        -ILogger _logger
        +GetAllCommandes()
        +GetCommandeById(Guid id)
        +CreateCommande(CreateCommandeDto dto)
        +UpdateCommande(Guid id, UpdateCommandeDto dto)
        +DeleteCommande(Guid id)
    }

    class LigneCommandeController {
        -ILigneService _ligneService
        -ILogger _logger
        +GetLignesByCommande(Guid commandeId)
        +CreateLigne(CreateLigneCommandeDto dto)
        +UpdateLigne(Guid id, UpdateLigneCommandeDto dto)
        +DeleteLigne(Guid id)
    }

    class IDossierService {
        <<interface>>
        +Task~IEnumerable~DossierDto~~ GetAllDossiersAsync()
        +Task~DossierDto~ GetDossierByIdAsync(Guid id)
        +Task~DossierDto~ GetDossierByNoAsync(string noDossier)
        +Task~Guid~ CreateDossierAsync(CreateDossierDto dto)
        +Task~bool~ UpdateDossierAsync(Guid id, UpdateDossierDto dto)
        +Task~bool~ DeleteDossierAsync(Guid id)
    }

    class DossierService {
        -IDossierRepository _repository
        -IMapper _mapper
        -DossierNumberGenerator _numberGenerator
        +Task~IEnumerable~DossierDto~~ GetAllDossiersAsync()
        +Task~DossierDto~ GetDossierByIdAsync(Guid id)
        +Task~DossierDto~ GetDossierByNoAsync(string noDossier)
        +Task~Guid~ CreateDossierAsync(CreateDossierDto dto)
        +Task~bool~ UpdateDossierAsync(Guid id, UpdateDossierDto dto)
        +Task~bool~ DeleteDossierAsync(Guid id)
    }

    class DossierNumberGenerator {
        -IDossierRepository _repository
        +Task~string~ GenerateDossierNumberAsync(int module)
    }

    %% Relations
    DossierController --> IDossierService
    CommandeController --> ICommandeService
    LigneCommandeController --> ILigneService
    IDossierService <|.. DossierService
    DossierService --> DossierNumberGenerator
```

### 1.3 Modèle CQRS

```mermaid
classDiagram
    class IMediator {
        <<interface>>
        +Task~TResponse~ Send~TResponse~(IRequest~TResponse~ request)
    }

    class CreateDossierCommand {
        +Guid Transitaire
        +string ImportateurNom
        +string ImportateurAdresse
        +string ImportateurPays
        +string ImportateurNIU
        +string ImportateurCoordonnees
        +string ImportateurRaisonSociale
        +string ImportateurNoRC
        +string ImportateurNoCodeActivite
        +string ExportateurNom
        +string ExportateurAdresse
        +string ExportateurPays
        +string ExportateurNIU
        +string ExportateurCoordonnees
        +string ExportateurRaisonSociale
        +string ExportateurNoRC
        +string ExportateurNoCodeActivite
        +string Departement
        +string Module
    }

    class CreateDossierCommandHandler {
        -IDossierRepository _repository
        -IMapper _mapper
        -DossierNumberGenerator _numberGenerator
        +Task~Guid~ Handle(CreateDossierCommand request, CancellationToken cancellationToken)
    }

    class GetAllDossiersQuery {
        +string Type
        +DateTime DateDebut
        +DateTime DateFin
    }

    class GetAllDossiersQueryHandler {
        -IDossierRepository _repository
        -IMapper _mapper
        +Task~IEnumerable~DossierDto~~ Handle(GetAllDossiersQuery request, CancellationToken cancellationToken)
    }

    class IRequest~TResponse~ {
        <<interface>>
    }

    class ICommand~TResponse~ {
        <<interface>>
    }

    class IQuery~TResponse~ {
        <<interface>>
    }

    %% Relations
    IRequest <|-- ICommand
    IRequest <|-- IQuery
    ICommand <|.. CreateDossierCommand
    IQuery <|.. GetAllDossiersQuery
    IMediator <|.. MediatR
    CreateDossierCommandHandler --> CreateDossierCommand
    GetAllDossiersQueryHandler --> GetAllDossiersQuery
```

---

## 2. DIAGRAMME DE SÉQUENCE DÉTAILLÉ

### 2.1 Création Complète d'un Dossier avec Commande

```mermaid
sequenceDiagram
    participant U as Transitaire/Importateur/Exportateur
    participant A as API Gateway
    participant C as DossierController
    participant M as MediatR
    participant H as CreateDossierHandler
    participant S as DossierService
    participant G as NumberGenerator
    participant R as Repository
    participant DB as Database

    U->>A: POST /api/dossiers
    A->>C: CreateDossier(CreateDossierDto)
    C->>M: Send(CreateDossierCommand)
    M->>H: Handle(CreateDossierCommand)
    
    H->>H: Validate Command
    H->>G: GenerateDossierNumberAsync(module)
    G->>R: GetLastDossierAsync()
    R->>DB: SELECT TOP 1 * FROM Dossiers ORDER BY ID DESC
    DB-->>R: LastDossier
    R-->>G: LastDossier
    G->>G: Generate Number (DI-XXXXXX-MA/AR/RO/FL)
    G-->>H: GeneratedNumber
    
    H->>S: CreateDossierAsync(dto)
    S->>S: Map DTO to Entity
    S->>R: CreateAsync(dossier)
    R->>DB: INSERT INTO Dossiers (...)
    DB-->>R: CreatedDossier
    R-->>S: CreatedDossier
    S-->>H: DossierId
    H-->>M: DossierId
    M-->>C: DossierId
    C-->>A: 201 Created + DossierId
    A-->>U: Success Response
```

### 2.2 Consultation d'un Dossier avec Relations

```mermaid
sequenceDiagram
    participant U as Transitaire/Importateur/Exportateur
    participant A as API Gateway
    participant C as DossierController
    participant M as MediatR
    participant H as GetDossierHandler
    participant S as DossierService
    participant R as Repository
    participant DB as Database

    U->>A: GET /api/dossiers/{id}
    A->>C: GetDossierById(id)
    C->>M: Send(GetDossierByIdQuery)
    M->>H: Handle(GetDossierByIdQuery)
    
    H->>S: GetDossierByIdAsync(id)
    S->>R: GetByIdAsync(id)
    R->>DB: SELECT * FROM Dossiers WHERE ID = @id
    DB-->>R: Dossier
    R-->>S: Dossier
    
    S->>S: Load Related Data (Commande, Lignes, Transport)
    S->>R: GetCommandeByDossierId(dossierId)
    R->>DB: SELECT * FROM Commandes WHERE DossierId = @dossierId
    DB-->>R: Commande
    R-->>S: Commande
    
    S->>R: GetLignesByCommandeId(commandeId)
    R->>DB: SELECT * FROM LignesCommandes WHERE CommandeId = @commandeId
    DB-->>R: Lignes
    R-->>S: Lignes
    
    S->>S: Map to DTO
    S-->>H: DossierDto
    H-->>M: DossierDto
    M-->>C: DossierDto
    C-->>A: 200 OK + DossierDto
    A-->>U: Dossier Data
```

### 2.3 Validation et Soumission de Dossier

```mermaid
sequenceDiagram
    participant U as Transitaire/Importateur/Exportateur
    participant A as API Gateway
    participant C as DossierController
    participant V as Validator
    participant D as Directions (Commerce/Banques/DGMREF)
    participant S as DossierService
    participant R as Repository
    participant DB as Database

    U->>A: POST /api/dossiers/{id}/soumettre
    A->>C: SoumettreDossier(id)
    
    C->>V: Validate Dossier Completeness
    V->>V: Check Required Fields
    V->>V: Validate Business Rules
    V-->>C: Validation Result
    
    alt Validation Success
        C->>D: Submit for Approval
        D->>D: Review Declaration
        D->>D: Make Decision (Approve/Reject with Motifs)
        D-->>C: Decision Result
        
        alt Approval
            C->>S: UpdateDossierStatus(id, "Approuvé")
            S->>R: UpdateAsync(dossier)
            R->>DB: UPDATE Dossiers SET Etat = 100 WHERE ID = @id
            DB-->>R: Updated
            R-->>S: Updated
            S-->>C: Success
            C-->>A: 200 OK + "Dossier approuvé"
            A-->>U: Success Response
        else Rejection
            C->>S: UpdateDossierStatus(id, "Rejeté")
            S->>R: UpdateAsync(dossier)
            R->>DB: UPDATE Dossiers SET Etat = 90, MotifRejet = @motif WHERE ID = @id
            DB-->>R: Updated
            R-->>S: Updated
            S-->>C: Success
            C-->>A: 200 OK + "Dossier rejeté avec motifs"
            A-->>U: Rejection Response with Motifs
        end
    else Validation Failed
        C-->>A: 400 Bad Request + Errors
        A-->>U: Error Response
    end
```

---

## 3. DIAGRAMME DE COMPOSANT DÉTAILLÉ

### 3.1 Architecture des Composants

```mermaid
graph TB
    subgraph "Frontend Layer"
        A[Angular Portal]
        A1[Dossier Module]
        A2[Commande Module]
        A3[Ligne Module]
        A --> A1
        A --> A2
        A --> A3
    end

    subgraph "API Gateway Layer"
        B[ASP.NET Core API]
        B1[DossierController]
        B2[CommandeController]
        B3[LigneCommandeController]
        B --> B1
        B --> B2
        B --> B3
    end

    subgraph "Application Layer"
        C[Application Services]
        C1[DossierService]
        C2[CommandeService]
        C3[LigneService]
        C4[DossierNumberGenerator]
        C --> C1
        C --> C2
        C --> C3
        C --> C4
    end

    subgraph "CQRS Layer"
        D[MediatR]
        D1[Commands]
        D2[Queries]
        D3[Handlers]
        D --> D1
        D --> D2
        D --> D3
    end

    subgraph "Domain Layer"
        E[Domain Models]
        E1[Dossier]
        E2[Commande]
        E3[LignesCommande]
        E4[Transport Models]
        E --> E1
        E --> E2
        E --> E3
        E --> E4
    end

    subgraph "Infrastructure Layer"
        F[Infrastructure]
        F1[Entity Framework]
        F2[SQL Server]
        F3[Repositories]
        F --> F1
        F --> F2
        F --> F3
    end

    subgraph "External Systems"
        G[External APIs]
        G1[Customs API]
        G2[Banking API]
        G3[Port API]
    end

    A --> B
    B --> C
    C --> D
    D --> E
    E --> F
    F --> G
```

### 3.2 Flux de Données

```mermaid
flowchart TD
    A[User Input] --> B[Angular Form]
    B --> C[HTTP Request]
    C --> D[API Controller]
    D --> E[Command/Query]
    E --> F[Handler]
    F --> G[Service]
    G --> H[Repository]
    H --> I[Database]
    I --> H
    H --> G
    G --> F
    F --> J[Response]
    J --> D
    D --> K[HTTP Response]
    K --> L[Angular Component]
    L --> M[UI Update]
```

---

## 4. DIAGRAMME D'ÉTAT

### 4.1 Cycle de Vie d'un Dossier

```mermaid
stateDiagram-v2
    [*] --> Brouillon
    Brouillon --> EnCours : Création
    EnCours --> Soumis : Soumission
    Soumis --> EnValidation : Réception
    EnValidation --> Valide : Validation OK
    EnValidation --> Rejete : Validation KO
    Valide --> Approuve : Approbation
    Approuve --> Termine : Finalisation
    Rejete --> EnCours : Correction
    Termine --> [*]
    
    note right of Brouillon
        État initial
        Données incomplètes
    end note
    
    note right of EnCours
        Saisie en cours
        Données en cours de saisie
    end note
    
    note right of Soumis
        Dossier soumis
        En attente de validation
    end note
    
    note right of EnValidation
        En cours de validation
        Contrôle par les douanes
    end note
    
    note right of Valide
        Validation réussie
        Conforme aux règles
    end note
    
    note right of Rejete
        Validation échouée
        Corrections nécessaires
    end note
    
    note right of Approuve
        Dossier approuvé
        Prêt pour dédouanement
    end note
    
    note right of Termine
        Dossier terminé
        Dédouanement effectué
    end note
```

---

## 5. DIAGRAMME D'ACTIVITÉ

### 5.1 Processus de Création de Dossier

```mermaid
flowchart TD
    A[Début] --> B[Saisie Informations Importateur]
    B --> C{Saisie Complète?}
    C -->|Non| B
    C -->|Oui| D[Saisie Informations Exportateur]
    D --> E{Saisie Complète?}
    E -->|Non| D
    E -->|Oui| F[Génération Numéro Dossier]
    F --> G[Création Entité Dossier]
    G --> H[Sauvegarde Base de Données]
    H --> I{Succès?}
    I -->|Non| J[Erreur]
    I -->|Oui| K[Retour Numéro Dossier]
    K --> L[Fin]
    J --> L
```

### 5.2 Processus de Validation

```mermaid
flowchart TD
    A[Dossier Soumis] --> B[Contrôle Completude]
    B --> C{Complet?}
    C -->|Non| D[Retour Transitaire]
    C -->|Oui| E[Validation Réglementaire]
    E --> F{Conforme?}
    F -->|Non| G[Rejet avec Motifs]
    F -->|Oui| H[Approbation]
    G --> I[Correction par Transitaire]
    I --> A
    H --> J[Notification Approbation]
    J --> K[Fin]
```

---

**Document généré le** : $(Get-Date -Format "dd/MM/yyyy HH:mm")
**Version** : 1.0
**Responsable** : Équipe de développement GUOT

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DeclarationImportationService.Application.DTOs;

public class CommandeDetailDto
{
    public Guid ID { get; set; }
    public Guid DossierId { get; set; }
    public required string NoFacture { get; set; }
    public required string Intitule { get; set; }
    public string Incoterm { get; set; } = null!;
    public string Devise { get; set; } = null!;
    public string PaysProvenance { get; set; } = null!;
    public string PaysDebarquement { get; set; } = null!;
    public string PaysDestination { get; set; } = null!;
    public required string DestinationFinale { get; set; }
    public string RelationsFournisseur { get; set; } = null!;
    public string BureauDouane { get; set; } = null!;
    public string? UniteDeChargement { get; set; }
    public string MotifTransaction { get; set; } = null!;
    public string? ModalitesPaiement { get; set; }
    public string EcheanceTransfert { get; set; } = null!;
    public string DomicilBanque { get; set; } = null!;
    public required string DomicilAgence { get; set; }
    public required string DomicilNoCompte { get; set; }
    public decimal? FretDevise { get; set; }
    public decimal? FretFCFA { get; set; }
    public decimal? AssuranceDevise { get; set; }
    public decimal? AssuranceFCFA { get; set; }
    public decimal? AutresChargesDevise { get; set; }
    public decimal? AutresChargesFCFA { get; set; }
    public string? IncotermLignes { get; set; }
    public decimal? MasseBrute { get; set; }
    public decimal? MasseNette { get; set; }
    public decimal? ValeurDevise { get; set; }
    public decimal? ValeurFCFA { get; set; }
    public decimal? Volume { get; set; }

    // Champs de transport au niveau racine
    public string? PortEmbarquement { get; set; }
    public string? PortDebarquement { get; set; }
    public string? AeroportEmbarquement { get; set; }
    public string? AeroportDebarquement { get; set; }
    public string? RouteNationale { get; set; }
    public string? FleuveEmbarquement { get; set; }
    public string? FleuveDebarquement { get; set; }

    // Lignes de commande
    public ICollection<LignesCommandeDto> LignesCommandes { get; set; } = new List<LignesCommandeDto>();
} 

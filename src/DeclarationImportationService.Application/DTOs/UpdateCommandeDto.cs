namespace DeclarationImportationService.Application.DTOs;

using System;
using System.ComponentModel.DataAnnotations;

public class UpdateCommandeDto
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    public Guid DossierId { get; set; }

    [Required]
    public string NoFacture { get; set; } = string.Empty;

    [Required]
    public string Intitule { get; set; } = string.Empty;

    [Required]
    public string Incoterm { get; set; } = null!;

    [Required]
    public string Devise { get; set; } = null!;

    [Required]
    public string PaysProvenance { get; set; } = null!;

    [Required]
    public string PaysDebarquement { get; set; } = null!;

    [Required]
    public string PaysDestination { get; set; } = null!;

    [Required]
    public string DestinationFinale { get; set; } = string.Empty;

    [Required]
    public string RelationsFournisseur { get; set; } = null!;

    [Required]
    public string BureauDouane { get; set; } = null!;

    public string? UniteDeChargement { get; set; }

    [Required]
    public string MotifTransaction { get; set; } = string.Empty;

    public string? ModalitesPaiement { get; set; }

    [Required]
    public string EcheanceTransfert { get; set; } = string.Empty;

    [Required]
    public string DomicilBanque { get; set; } = null!;

    [Required]
    public string DomicilAgence { get; set; } = string.Empty;

    [Required]
    public string DomicilNoCompte { get; set; } = string.Empty;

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

    // Propriétés de transport
    public string? PortEmbarquement { get; set; }
    public string? PortDebarquement { get; set; }
    public string? AeroportEmbarquement { get; set; }
    public string? AeroportDebarquement { get; set; }
    public string? RouteNationale { get; set; }
    public string? FleuveEmbarquement { get; set; }
    public string? FleuveDebarquement { get; set; }
} 

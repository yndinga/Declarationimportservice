namespace GuotDossierImportation.Application.DTOs;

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
    public Guid Incoterm { get; set; }

    [Required]
    public Guid Devise { get; set; }

    [Required]
    public Guid PaysProvenance { get; set; }

    [Required]
    public Guid PaysDebarquement { get; set; }

    [Required]
    public Guid PaysDestination { get; set; }

    [Required]
    public string DestinationFinale { get; set; } = string.Empty;

    [Required]
    public Guid RelationsFournisseur { get; set; }

    [Required]
    public Guid BureauDedouanement { get; set; }

    [Required]
    public string MotifTransaction { get; set; } = string.Empty;

    [Required]
    public string EcheanceTransfert { get; set; } = string.Empty;

    [Required]
    public Guid DomicilBanque { get; set; }

    [Required]
    public string DomicilAgence { get; set; } = string.Empty;

    [Required]
    public string DomicilNoCompte { get; set; } = string.Empty;

    public decimal? FretDevise { get; set; }
    public decimal? FretFCFA { get; set; }
    public decimal? AssuranceDevise { get; set; }
    public long? AssuranceFCFA { get; set; }
    public decimal? AutresChargesDevise { get; set; }
    public decimal? AutresChargesFCFA { get; set; }
    public Guid? IncotermLignes { get; set; }
    public decimal? MasseBrute { get; set; }
    public decimal? MasseNette { get; set; }
    public decimal? ValeurDevise { get; set; }
    public decimal? ValeurFCFA { get; set; }
    public decimal? Volume { get; set; }

    // Propriétés de transport
    public Guid? PortEmbarquement { get; set; }
    public Guid? PortDebarquement { get; set; }
    public Guid? AeroportEmbarquement { get; set; }
    public Guid? AeroportDebarquement { get; set; }
    public Guid? RouteNationale { get; set; }
    public Guid? FleuveEmbarquement { get; set; }
    public Guid? FleuveDebarquement { get; set; }
} 
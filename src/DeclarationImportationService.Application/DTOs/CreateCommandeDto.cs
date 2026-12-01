namespace DeclarationImportationService.Application.DTOs; 
using System;
using System.ComponentModel.DataAnnotations;

public class CreateCommandeDto
{
    /// <summary>GUID du dossier (ex: 3878b6c8-bec8-4767-7c40-08de667c622d).</summary>
    [Required(ErrorMessage = "Le DossierId (GUID) est obligatoire.")]
    public Guid DossierId { get; set; }

    [Required]
    [MaxLength(50)]
    public string NoFacture { get; set; } = null!;

    [Required]
    [MaxLength(500)]
    public string Intitule { get; set; } = null!;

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
    public string DestinationFinale { get; set; } = null!;

    [Required]
    public string RelationsFournisseur { get; set; } = null!;

    [Required]
    public string BureauDouane { get; set; } = null!;

    public string? UniteDeChargement { get; set; }

    [Required]
    public string MotifTransaction { get; set; } = null!;

    public string? ModalitesPaiement { get; set; }

    [Required]
    public string EcheanceTransfert { get; set; } = null!;

    public string? DomicilBanque { get; set; }
    public string? DomicilAgence { get; set; }
    public string? DomicilNoCompte { get; set; }
    public decimal? FretDevise { get; set; }
    public decimal? AssuranceDevise { get; set; }
    public decimal? AutresChargesDevise { get; set; }

    // 🚢 Transport Maritime
    public string? PortEmbarquement { get; set; }
    public string? PortDebarquement { get; set; }

    // ✈️ Transport Aérien
    public string? AeroportEmbarquement { get; set; }
    public string? AeroportDebarquement { get; set; }

    // 🚛 Transport Terrestre
    public string? RouteNationale { get; set; }

    // 🚢 Transport Fluvial
    public string? FleuveEmbarquement { get; set; }
    public string? FleuveDebarquement { get; set; }
} 

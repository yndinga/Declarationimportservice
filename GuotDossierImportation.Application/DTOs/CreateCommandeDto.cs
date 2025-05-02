namespace GuotDossierImportation.Application.DTOs; 
using System;
using System.ComponentModel.DataAnnotations;

public class CreateCommandeDto
{
    [Required]
    public Guid DossierId { get; set; }

    [Required]
    [MaxLength(50)]
    public string NoFacture { get; set; }

    [Required]
    [MaxLength(500)]
    public string Intitule { get; set; }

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
    public string DestinationFinale { get; set; }

    [Required]
    public Guid RelationsFournisseur { get; set; }

    [Required]
    public Guid BureauDedouanement { get; set; }

    [Required]
    public string MotifTransaction { get; set; }

    [Required]
    public string EcheanceTransfert { get; set; }

    public Guid? DomicilBanque { get; set; }
    public string? DomicilAgence { get; set; }
    public string? DomicilNoCompte { get; set; }
    public decimal? FretDevise { get; set; }
    public decimal? AssuranceDevise { get; set; }
    public decimal? AutresChargesDevise { get; set; }

    // 🚢 Transport Maritime
    public Guid? PortEmbarquement { get; set; }
    public Guid? PortDebarquement { get; set; }

    // ✈️ Transport Aérien
    public Guid? AeroportEmbarquement { get; set; }
    public Guid? AeroportDebarquement { get; set; }

    // 🚛 Transport Terrestre
    public Guid? RouteNationale { get; set; }

    // 🚢 Transport Fluvial
    public Guid? FleuveEmbarquement { get; set; }
    public Guid? FleuveDebarquement { get; set; }
} 
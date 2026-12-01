namespace DeclarationImportationService.Application.DTOs; 
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class CommandeDto
{
    public Guid ID { get; set; }
    [Required(ErrorMessage = "Le numéro du dossier est requis.")]
    public Guid DossierId { get; set; }

    [Required(ErrorMessage = "Le numéro de facture est requis.")]
    [MaxLength(50, ErrorMessage = "Le numéro de facture ne doit pas dépasser 50 caractères.")]
    public string NoFacture { get; set; } = null!;

    [Required(ErrorMessage = "L'intitulé est requis.")]
    [MaxLength(500, ErrorMessage = "L'intitulé ne doit pas dépasser 500 caractères.")]
    public string Intitule { get; set; } = default!;

    [Required(ErrorMessage = "L'Incoterm est requis.")]
    public string Incoterm { get; set; } = null!;

    [Required(ErrorMessage = "La devise est requise.")]
    public string Devise { get; set; } = null!;

    [Required(ErrorMessage = "Le pays de provenance est requis.")]
    public string PaysProvenance { get; set; } = null!;

    [Required(ErrorMessage = "Le pays de débarquement est requis.")]
    public string PaysDebarquement { get; set; } = null!;

    [Required(ErrorMessage = "Le pays de destination est requis.")]
    public string PaysDestination { get; set; } = null!;

    [Required(ErrorMessage = "La destination finale est requise.")]
    public string DestinationFinale { get; set; } = default!;

    [Required(ErrorMessage = "La relation avec le fournisseur est requise.")]
    public string RelationsFournisseur { get; set; } = null!;

    [Required(ErrorMessage = "Le bureau de douanes est requis.")]
    public string BureauDouane { get; set; } = null!;

    public string? UniteDeChargement { get; set; }

    [Required(ErrorMessage = "Le motif de transaction est requis.")]
    public string MotifTransaction { get; set; } = default!;

    public string? ModalitesPaiement { get; set; }

    [Required(ErrorMessage = "L'échéance du transfert est requise.")]
    public string EcheanceTransfert { get; set; } = default!;

    [Required(ErrorMessage = "La domiciliation bancaire est requise.")]
    public string DomicilBanque { get; set; } = null!;

    [Required(ErrorMessage = "L'agence de domiciliation est requise.")]
    public string DomicilAgence { get; set; } = default!;

    [Required(ErrorMessage = "Le numéro de compte de domiciliation est requis.")]
    [MaxLength(30, ErrorMessage = "Le numéro de compte ne doit pas dépasser 30 caractères.")]
    public string DomicilNoCompte { get; set; } = default!;

    [Range(0, double.MaxValue, ErrorMessage = "Le montant du fret en devise doit être positif.")]
    public decimal? FretDevise { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Le montant du fret en FCFA doit être positif.")]
    public decimal? FretFCFA { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Le montant de l'assurance en devise doit être positif.")]
    public decimal? AssuranceDevise { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Le montant de l'assurance en FCFA doit être positif.")]
    public decimal? AssuranceFCFA { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Le montant des autres charges en devise doit être positif.")]
    public decimal? AutresChargesDevise { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Le montant des autres charges en FCFA doit être positif.")]
    public decimal? AutresChargesFCFA { get; set; }

    public string? IncotermLignes { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "La masse brute doit être positive.")]
    public decimal? MasseBrute { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "La masse nette doit être positive.")]
    public decimal? MasseNette { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "La valeur en devise doit être positive.")]
    public decimal? ValeurDevise { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "La valeur en FCFA doit être positive.")]
    public decimal? ValeurFCFA { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Le volume doit être positif.")]
    public decimal? Volume { get; set; }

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
    public ICollection<LignesCommandeDto> LignesCommandes { get; set; } = new List<LignesCommandeDto>();
}

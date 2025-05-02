namespace GuotDossierImportation.Application.DTOs; 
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
    public string NoFacture { get; set; }

    [Required(ErrorMessage = "L'intitulé est requis.")]
    [MaxLength(500, ErrorMessage = "L'intitulé ne doit pas dépasser 500 caractères.")]
    public string Intitule { get; set; } = default!;

    [Required(ErrorMessage = "L'Incoterm est requis.")]
    public Guid Incoterm { get; set; }

    [Required(ErrorMessage = "La devise est requise.")]
    public Guid Devise { get; set; }

    [Required(ErrorMessage = "Le pays de provenance est requis.")]
    public Guid PaysProvenance { get; set; }

    [Required(ErrorMessage = "Le pays de débarquement est requis.")]
    public Guid PaysDebarquement { get; set; }

    [Required(ErrorMessage = "Le pays de destination est requis.")]
    public Guid PaysDestination { get; set; }

    [Required(ErrorMessage = "La destination finale est requise.")]
    public string DestinationFinale { get; set; } = default!;

    [Required(ErrorMessage = "La relation avec le fournisseur est requise.")]
    public Guid RelationsFournisseur { get; set; }

    [Required(ErrorMessage = "Le bureau de dédouanement est requis.")]
    public Guid BureauDedouanement { get; set; }

    [Required(ErrorMessage = "Le motif de transaction est requis.")]
    public string MotifTransaction { get; set; } = default!;

    [Required(ErrorMessage = "L'échéance du transfert est requise.")]
    public string EcheanceTransfert { get; set; } = default!;

    [Required(ErrorMessage = "La domiciliation bancaire est requise.")]
    public Guid DomicilBanque { get; set; }

    [Required(ErrorMessage = "L'agence de domiciliation est requise.")]
    public string DomicilAgence { get; set; } = default!;

    [Required(ErrorMessage = "Le numéro de compte de domiciliation est requis.")]
    [MaxLength(30, ErrorMessage = "Le numéro de compte ne doit pas dépasser 30 caractères.")]
    public string DomicilNoCompte { get; set; } = default!;

    [Range(0, double.MaxValue, ErrorMessage = "Le montant du fret en devise doit être positif.")]
    public decimal? FretDevise { get; set; }

    [Range(0, long.MaxValue, ErrorMessage = "Le montant du fret en FCFA doit être positif.")]
    public long? FretFCFA { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Le montant de l'assurance en devise doit être positif.")]
    public decimal? AssuranceDevise { get; set; }

    [Range(0, long.MaxValue, ErrorMessage = "Le montant de l'assurance en FCFA doit être positif.")]
    public long? AssuranceFCFA { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Le montant des autres charges en devise doit être positif.")]
    public decimal? AutresChargesDevise { get; set; }

    [Range(0, long.MaxValue, ErrorMessage = "Le montant des autres charges en FCFA doit être positif.")]
    public long? AutresChargesFCFA { get; set; }

    public Guid? IncotermLignes { get; set; }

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

    public ICollection<LignesCommandeDto> LignesCommandes { get; set; } = new List<LignesCommandeDto>();
}

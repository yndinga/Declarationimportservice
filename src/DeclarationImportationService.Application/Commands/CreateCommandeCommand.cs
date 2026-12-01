namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using System;

public class CreateCommandeCommand : ICommand<Guid>
{
    public Guid DossierId { get; set; }
    public required string NoFacture { get; set; }
    public required string Intitule { get; set; }
    public required string Incoterm { get; set; }
    public required string Devise { get; set; }
    public required string PaysProvenance { get; set; }
    public required string PaysDebarquement { get; set; }
    public required string PaysDestination { get; set; }
    public required string DestinationFinale { get; set; }
    public required string RelationsFournisseur { get; set; }
    public required string BureauDouane { get; set; }
    public string? UniteDeChargement { get; set; }
    public required string MotifTransaction { get; set; }
    public string? ModalitesPaiement { get; set; }
    public required string EcheanceTransfert { get; set; }
    public required string DomicilBanque { get; set; }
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
    
    // Propriétés de transport
    public string? PortEmbarquement { get; set; }
    public string? PortDebarquement { get; set; }
    public string? AeroportEmbarquement { get; set; }
    public string? AeroportDebarquement { get; set; }
    public string? RouteNationale { get; set; }
    public string? FleuveEmbarquement { get; set; }
    public string? FleuveDebarquement { get; set; }

    // Propriétés de base
    public DateTime CreerLe { get; set; } = DateTime.Now;
    public DateTime ModifierLe { get; set; } = DateTime.Now;
    public required string CreerPar { get; set; }
    public required string ModifierPar { get; set; }
} 

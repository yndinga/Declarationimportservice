namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using System;

public class UpdateCommandeCommand : ICommand<bool>
{
    public Guid Id { get; set; }
    public Guid DossierId { get; set; }
    public required string NoFacture { get; set; }
    public required string Intitule { get; set; }
    public Guid Incoterm { get; set; }
    public Guid Devise { get; set; }
    public Guid PaysProvenance { get; set; }
    public Guid PaysDebarquement { get; set; }
    public Guid PaysDestination { get; set; }
    public required string DestinationFinale { get; set; }
    public Guid RelationsFournisseur { get; set; }
    public Guid BureauDouane { get; set; }
    public string? UniteDeChargement { get; set; }
    public required string MotifTransaction { get; set; }
    public string? ModalitesPaiement { get; set; }
    public required string EcheanceTransfert { get; set; }
    public Guid DomicilBanque { get; set; }
    public required string DomicilAgence { get; set; }
    public required string DomicilNoCompte { get; set; }
    public decimal? FretDevise { get; set; }
    public decimal? FretFCFA { get; set; }
    public decimal? AssuranceDevise { get; set; }
    public decimal? AssuranceFCFA { get; set; }
    public decimal? AutresChargesDevise { get; set; }
    public decimal? AutresChargesFCFA { get; set; }
    public Guid? IncotermLignes { get; set; }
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

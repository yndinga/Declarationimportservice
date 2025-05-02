namespace GuotDossierImportation.Application.Commands;

using GuotDossierImportation.Application.Common.Interfaces;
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
    public Guid BureauDedouanement { get; set; }
    public required string MotifTransaction { get; set; }
    public required string EcheanceTransfert { get; set; }
    public Guid DomicilBanque { get; set; }
    public required string DomicilAgence { get; set; }
    public required string DomicilNoCompte { get; set; }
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
namespace GuotDossierImportation.Application.Commands;

using GuotDossierImportation.Application.Common.Interfaces;
using System;

public class CreateCommandeCommand : ICommand<Guid>
{
    public Guid DossierId { get; set; }
    public required string NoFacture { get; set; }
    public required string Intitule { get; set; }
    public required Guid Incoterm { get; set; }
    public required Guid Devise { get; set; }
    public required Guid PaysProvenance { get; set; }
    public required Guid PaysDebarquement { get; set; }
    public required Guid PaysDestination { get; set; }
    public required string DestinationFinale { get; set; }
    public required Guid RelationsFournisseur { get; set; }
    public required Guid BureauDedouanement { get; set; }
    public required string MotifTransaction { get; set; }
    public required string EcheanceTransfert { get; set; }
    public required Guid DomicilBanque { get; set; }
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

    // Propriétés de base
    public DateTime CreerLe { get; set; } = DateTime.Now;
    public DateTime ModifierLe { get; set; } = DateTime.Now;
    public required string CreerPar { get; set; }
    public required string ModifierPar { get; set; }
} 
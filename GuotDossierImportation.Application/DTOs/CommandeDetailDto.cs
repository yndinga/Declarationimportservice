using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GuotDossierImportation.Application.DTOs;

public class CommandeDetailDto
{
    public Guid ID { get; set; }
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
    public long? FretFCFA { get; set; }
    public decimal? AssuranceDevise { get; set; }
    public long? AssuranceFCFA { get; set; }
    public decimal? AutresChargesDevise { get; set; }
    public long? AutresChargesFCFA { get; set; }
    public Guid? IncotermLignes { get; set; }
    public decimal? MasseBrute { get; set; }
    public decimal? MasseNette { get; set; }
    public decimal? ValeurDevise { get; set; }
    public decimal? ValeurFCFA { get; set; }
    public decimal? Volume { get; set; }

    // Champs de transport au niveau racine
    public Guid? PortEmbarquement { get; set; }
    public Guid? PortDebarquement { get; set; }
    public Guid? AeroportEmbarquement { get; set; }
    public Guid? AeroportDebarquement { get; set; }
    public Guid? RouteNationale { get; set; }
    public Guid? FleuveEmbarquement { get; set; }
    public Guid? FleuveDebarquement { get; set; }

    // Lignes de commande
    public ICollection<LignesCommandeDto> LignesCommandes { get; set; } = new List<LignesCommandeDto>();
} 
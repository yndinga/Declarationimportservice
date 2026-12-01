namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using System;

public class CreateLignesCommandeCommand : ICommand<Guid>
{
    public Guid CommandeId { get; set; }
    public required string PositionTarifaire { get; set; }
    public required string Designation { get; set; }
    public required string Marque { get; set; }
    public required string Colisage { get; set; }
    public decimal? MasseBrute { get; set; }
    public decimal? MasseNette { get; set; }
    public decimal? Volume { get; set; }
    public decimal? Quantite { get; set; }
    public decimal? PrixUnitaire { get; set; }
    public decimal? ValeurDevise { get; set; }
    public decimal? ValeurFCFA { get; set; }
    public string? UniteStatistique { get; set; }
    public string? PaysOrigine { get; set; }
} 

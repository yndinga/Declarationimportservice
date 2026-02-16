namespace DeclarationImportationService.Application.DTOs; 
using System;
using System.ComponentModel.DataAnnotations;

public class CreateLignesCommandeDto
{
    [Required]
    public Guid CommandeId { get; set; }

    [Required]
    public long PositionTarifaire { get; set; }

    [Required]
    public string Designation { get; set; } = string.Empty;

    [Required]
    public string Marque { get; set; } = string.Empty;

    [Required]
    public string Colisage { get; set; } = string.Empty;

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
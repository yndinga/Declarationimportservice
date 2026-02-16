using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeclarationImportationService.Domain.Models.Referentiel;

/// <summary>
/// Règles de routage pour créer des VisaDossiers à la soumission d'un dossier.
/// Une procédure stockée utilise cette table pour décider vers quel partenaire router,
/// en fonction de la position tarifaire et du montant de la transaction (ValeurFCFA).
/// Partenaire : Code du partenaire dans un microservice externe (Partenaires).
/// </summary>
[Table("RoutageVisas")]
public class RoutageVisa
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    [Column(TypeName = "nvarchar(50)")]
    public string? CodeEtat { get; set; }

    /// <summary>Code du partenaire (microservice Partenaires externe).</summary>
    [Column(TypeName = "nvarchar(50)")]
    public string? Partenaire { get; set; }

    [Column(TypeName = "nvarchar(50)")]
    public string? PositionTarifaire { get; set; }

    public int? ValeurMin { get; set; }

    public int? ValeurMax { get; set; }

    public bool Actif { get; set; } = true;
}

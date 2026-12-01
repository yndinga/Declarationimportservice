using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;
namespace DeclarationImportationService.Domain.Models.Referentiel;

[Table("Etats")]
public class Etat : BaseModel
{
    
    [Key]
    public Guid Id { get; set; }
public int Code { get; set; }

    public string Libelle { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string CodeEcran { get; set; } = string.Empty;

    public bool Actif { get; set; } = true;
}



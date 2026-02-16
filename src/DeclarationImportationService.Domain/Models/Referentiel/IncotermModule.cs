using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

/// <summary>Table de liaison many-to-many entre Incoterms et Modules.</summary>
[Table("IncotermsModules")]
public class IncotermModule : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    public Guid ModuleId { get; set; }
    public Guid IncotermId { get; set; }

    [ForeignKey(nameof(ModuleId))]
    public virtual Module? Module { get; set; }

    [ForeignKey(nameof(IncotermId))]
    public virtual Incoterm? Incoterm { get; set; }
}

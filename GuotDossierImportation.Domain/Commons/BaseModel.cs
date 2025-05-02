using System.ComponentModel.DataAnnotations.Schema;

namespace GuotDossierImportation.Domain.Commons;

public class BaseModel
{
    [Column(TypeName = "datetime2(0)")]
    public DateTime CreerLe { get; set; } = DateTime.Now;
    [Column(TypeName = "datetime2(0)")]
    public DateTime ModifierLe { get; set; } = DateTime.Now;
    public string? CreerPar { get; set; } = null;
    public string? ModifierPar { get; set; } = null;
}

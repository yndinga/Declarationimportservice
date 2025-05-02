namespace GuotDossierImportation.Domain.Models; 
using GuotDossierImportation.Domain.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Dossier: BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }
    [MaxLength(50)]
    public string? NoDossier { get; set; }
    public int Etat { get; set; } = 42;
    public required Guid Transitaire { get; set; }
    public required Guid Importateur { get; set; }
    public required Guid Exportateur { get; set; }

    [Column(TypeName = "datetime2(0)")]
    public DateTime? DateDebut { get; set; } = DateTime.Now;
    [Column(TypeName = "datetime2(0)")]
    public DateTime? DateFin { get; set; } = DateTime.Now;
    public required Guid Departement { get; set; }
    public required Guid Module { get; set; }

    public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
}

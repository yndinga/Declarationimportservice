namespace DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Domain.Commons;
using DeclarationImportationService.Domain.Models.Referentiel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Dossier : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }
    [MaxLength(50)]
    public string? NoDossier { get; set; }
    public int Etat { get; set; } = 42;
    public Guid Transitaire { get; set; }

    // Importateur
    public string? ImportateurNom { get; set; }
    public string? ImportateurAdresse { get; set; }
    public string? ImportateurPays { get; set; }
    public string? ImportateurNIU { get; set; }
    public string? ImportateurCoordonnees { get; set; }
    public string? ImportateurRaisonSociale { get; set; }
    public string? ImportateurNoRC { get; set; }
    public string? ImportateurNoCodeActivite { get; set; }

    // Exportateur
    public string? ExportateurNom { get; set; }
    public string? ExportateurAdresse { get; set; }
    public string? ExportateurPays { get; set; }
    public string? ExportateurCoordonnees { get; set; }
    public string? ExportateurRaisonSociale { get; set; }
    [Column(TypeName = "datetime2(0)")]
    public DateTime? DateDebut { get; set; } = DateTime.Now;
    [Column(TypeName = "datetime2(0)")]
    public DateTime? DateFin { get; set; } = DateTime.Now;
    public string? NotifierSMS { get; set; }
    public required string Departement { get; set; }
    public required string Module { get; set; }
    public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
    public ICollection<VisaDossier> VisaDossiers { get; set; } = new List<VisaDossier>();

    // Référentiel (liaisons par code)
    public Departement? DepartementRef { get; set; }
    public Module? ModuleRef { get; set; }
    public Pays? ImportateurPaysRef { get; set; }
    public Pays? ExportateurPaysRef { get; set; }
}

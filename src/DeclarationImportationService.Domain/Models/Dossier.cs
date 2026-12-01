namespace DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Domain.Commons;
using DeclarationImportationService.Domain.Models.Referentiel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Dossier : BaseModel
{
    public const int OcreMaxLength = 16;
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }
    [MaxLength(50)]
    public string? NoDossier { get; set; }
    public int Etat { get; set; } = 42;
    [Column(TypeName = "nvarchar(50)")]
    public string? Transitaire { get; set; }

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
    public DateTime? DateDebut { get; set; }
    [Column(TypeName = "datetime2(0)")]
    public DateTime? DateFin { get; set; }
    public string? NotifierSMS { get; set; }
    [MaxLength(OcreMaxLength)]
    [Column(TypeName = "nvarchar(16)")]
    public string OCRE { get; set; } = string.Empty;
    public string? PCRE { get; set; }
    [Column(TypeName = "nvarchar(10)")]
    public string Regime { get; set; } = "DI";
    public required string Departement { get; set; }
    [Column("ModeDeTransport")]
    public required string ModeDeTransport { get; set; }
    public bool Multimodal { get; private set; }
    public DiModeSecondaire? ModeSecondaire { get; private set; }

    public void SetModeSecondaire(string? code)
    {
        if (code is null)
            ModeSecondaire = null;
        else if (ModeSecondaire is null)
            ModeSecondaire = new DiModeSecondaire { CodeModeTransport = code };
        else
            ModeSecondaire.CodeModeTransport = code;

        Multimodal = ModeSecondaire is not null ||
            ModeDeTransport.Trim().ToUpperInvariant() is "MM" or "MULTIMODAL";
    }
    public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
    public ICollection<VisaDossier> VisaDossiers { get; set; } = new List<VisaDossier>();
    public ICollection<Amendement> Amendements { get; set; } = new List<Amendement>();

    // RÃ©fÃ©rentiel (liaisons par code)
    public Departement? DepartementRef { get; set; }
    public ModeDeTransport? ModeDeTransportRef { get; set; }
    public Pays? ImportateurPaysRef { get; set; }
    public Pays? ExportateurPaysRef { get; set; }
}


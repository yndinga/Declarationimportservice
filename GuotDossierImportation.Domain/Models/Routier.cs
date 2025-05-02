namespace GuotDossierImportation.Domain.Models; 
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuotDossierImportation.Domain.Commons;

[Table("Routiers")]
public class Routier: BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    [Required]
    public Guid CommandeId { get; set; }

    [Required]
    public Guid RouteNationale { get; set; }

    [ForeignKey("CommandeId")]
    public Commande Commande { get; set; }
}

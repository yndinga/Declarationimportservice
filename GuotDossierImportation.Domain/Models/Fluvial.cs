using GuotDossierImportation.Domain.Commons;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuotDossierImportation.Domain.Models;
public class Fluvial: BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }
    public Guid CommandeId { get; set; }

    [ForeignKey("CommandeId")]
    public Commande Commande { get; set; }
    public Guid FleuveEmbarquement { get; set; }
    public Guid FleuveDebarquement { get; set; }
}

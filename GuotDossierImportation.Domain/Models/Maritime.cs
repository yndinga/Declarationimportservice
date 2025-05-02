namespace GuotDossierImportation.Domain.Models;
using GuotDossierImportation.Domain.Commons;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class Maritime : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }
    public Guid CommandeId { get; set; }

    [ForeignKey("CommandeId")]
    public Commande Commande { get; set; }
    public Guid PortEmbarquement { get; set; }
    public Guid PortDebarquement { get; set; }
}

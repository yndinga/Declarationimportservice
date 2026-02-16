namespace DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Domain.Commons;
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
    public Commande? Commande { get; set; }
    public string PortEmbarquement { get; set; } = null!;
    public string PortDebarquement { get; set; } = null!;
}

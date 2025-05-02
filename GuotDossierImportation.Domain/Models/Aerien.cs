namespace GuotDossierImportation.Domain.Models; 
using GuotDossierImportation.Domain.Commons;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class Aerien: BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    [Required]
    public Guid CommandeId { get; set; }

    [ForeignKey("CommandeId")]
    public Commande Commande { get; set; }

    [Required]
    public Guid AeroportEmbarquement { get; set; }

    public Guid AeroportDebarquement { get; set; }

}

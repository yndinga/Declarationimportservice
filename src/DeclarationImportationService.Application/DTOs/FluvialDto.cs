using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeclarationImportationService.Application.DTOs;
public class FluvialDto
{
    public Guid ID { get; set; }
    public required Guid CommandeId { get; set; }
    public Guid FleuveEmbarquement { get; set; }
    public Guid FleuveDebarquement { get; set; }
}

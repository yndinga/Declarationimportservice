using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeclarationImportationService.Application.DTOs;
public class MaritimeDto
{
    public Guid ID { get; set; }
    public required Guid CommandeId { get; set; }
    public Guid PortEmbarquement { get; set; }
    public Guid PortDebarquement { get; set; }
}

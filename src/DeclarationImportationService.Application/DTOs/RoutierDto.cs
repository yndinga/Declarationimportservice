using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeclarationImportationService.Application.DTOs;
public class RoutierDto
{
    public Guid ID { get; set; }
    public required Guid CommandeId { get; set; }
    public Guid RouteNationale { get; set; }
}

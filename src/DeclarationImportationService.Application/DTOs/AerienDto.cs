using DeclarationImportationService.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeclarationImportationService.Application.DTOs;
public class AerienDto
{
    public Guid ID { get; set; }
    public required Guid CommandeId { get; set; }
    public Guid AeroportEmbarquement { get; set; }
    public Guid AeroportDebarquement { get; set; }
}

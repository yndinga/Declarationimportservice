namespace GuotDossierImportation.Application.DTOs; 
using System;
using System.ComponentModel.DataAnnotations;

public class CreateDossierDto
{
    [Required]
    public Guid Transitaire { get; set; }
    
    [Required]
    public Guid Importateur { get; set; }
    
    [Required]
    public Guid Exportateur { get; set; }
    
    public DateTime? DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    
    [Required]
    public Guid Departement { get; set; }
    
    [Required]
    public Guid Module { get; set; }
} 
namespace GuotDossierImportation.Application.DTOs; 
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class DossierDto
{
    public Guid ID { get; set; }
    public required string NoDossier { get; set; }
    public int Etat { get; set; }
    public Guid Transitaire { get; set; }
    public Guid Importateur { get; set; }
    public Guid Exportateur { get; set; }
    public DateTime? DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public required string NotifierSMS { get; set; }
    public Guid Departement { get; set; }
    public Guid Module { get; set; }
    public DateTime CreerLe { get; set; }
    public DateTime ModifierLe { get; set; }
    public required string CreerPar { get; set; }
    public required string ModifierPar { get; set; }
    public required ICollection<CommandeDetailDto> Commandes { get; set; }
}

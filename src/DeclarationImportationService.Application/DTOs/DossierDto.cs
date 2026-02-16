namespace DeclarationImportationService.Application.DTOs; 
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DeclarationImportationService.Domain.Enums;

public class DossierDto
{
    public Guid ID { get; set; }
    public string? NoDossier { get; set; }
    public int Etat { get; set; }
    public Guid Transitaire { get; set; }
    // Importateur
    public string? ImportateurNom { get; set; }
    public string? ImportateurAdresse { get; set; }
    public string? ImportateurPays { get; set; }
    public string? ImportateurNIU { get; set; }
    public string? ImportateurCoordonnees { get; set; }
    public string? ImportateurRaisonSociale { get; set; }
    public string? ImportateurNoRC { get; set; }
    public string? ImportateurNoCodeActivite { get; set; }
    // Exportateur
    public string? ExportateurNom { get; set; }
    public string? ExportateurAdresse { get; set; }
    public string? ExportateurPays { get; set; }
    public string? ExportateurCoordonnees { get; set; }
    public string? ExportateurRaisonSociale { get; set; }
    public DateTime? DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public string? NotifierSMS { get; set; }
    public string? Departement { get; set; }
    public string? Module { get; set; }
    public DateTime CreerLe { get; set; }
    public DateTime ModifierLe { get; set; }
    public string? CreerPar { get; set; }
    public string? ModifierPar { get; set; }
    public ICollection<CommandeDetailDto>? Commandes { get; set; }
}

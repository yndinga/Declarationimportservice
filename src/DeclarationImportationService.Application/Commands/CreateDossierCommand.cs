namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Domain.Enums;
using MediatR;
using System;

public class CreateDossierCommand : ICommand<Guid>, IRequest<Guid>
{
    public string? Transitaire { get; set; }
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
    public string? NotifierSMS { get; set; }
    public string? Regime { get; set; }
    public string? Departement { get; set; }
    public string? ModeDeTransport { get; set; }
    public string? ModeDeTransportSecondaire { get; set; }
} 

namespace DeclarationImportationService.Application.Queries;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.DTOs;
using System;

public class GetDossierByNoQuery : IQuery<DossierDto>
{
    public required string NoDossier { get; set; }

    public GetDossierByNoQuery(string noDossier)
    {
        NoDossier = noDossier;
    }
} 
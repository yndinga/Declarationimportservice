namespace GuotDossierImportation.Application.Queries;

using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Application.DTOs;
using System;

public class GetDossierByNoQuery : IQuery<DossierDto>
{
    public required string NoDossier { get; set; }

    public GetDossierByNoQuery(string noDossier)
    {
        NoDossier = noDossier;
    }
} 
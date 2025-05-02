namespace GuotDossierImportation.Application.Queries;

using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Application.DTOs;
using System.Collections.Generic;

public class GetAllDossiersQuery : IQuery<IEnumerable<DossierDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
} 
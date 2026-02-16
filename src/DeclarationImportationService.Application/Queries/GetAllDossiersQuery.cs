namespace DeclarationImportationService.Application.Queries;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.DTOs;
using System.Collections.Generic;

public class GetAllDossiersQuery : IQuery<IEnumerable<DossierDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
} 
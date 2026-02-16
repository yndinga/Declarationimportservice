namespace DeclarationImportationService.Application.Queries;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.DTOs;
using System;
using System.Collections.Generic;

public class GetLignesCommandeQuery : IQuery<IEnumerable<LignesCommandeDto>>
{
    public Guid CommandeId { get; set; }
} 
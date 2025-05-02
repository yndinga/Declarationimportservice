namespace GuotDossierImportation.Application.Queries;

using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Application.DTOs;
using System;
using System.Collections.Generic;

public class GetLignesCommandeQuery : IQuery<IEnumerable<LignesCommandeDto>>
{
    public Guid CommandeId { get; set; }
} 
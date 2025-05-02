namespace GuotDossierImportation.Application.Commands;

using GuotDossierImportation.Application.Common.Interfaces;
using MediatR;
using System;

public class CreateDossierCommand : ICommand<Guid>, IRequest<Guid>
{
    public Guid Transitaire { get; set; }
    public Guid Importateur { get; set; }
    public Guid Exportateur { get; set; }
    public Guid Departement { get; set; }
    public Guid Module { get; set; }
    public int Etat { get; set; } = 42;
} 
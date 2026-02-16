namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using MediatR;
using System;

public class SubmitDossierCommand : ICommand<string>, IRequest<string>
{
    public Guid DossierId { get; set; }

    public SubmitDossierCommand(Guid dossierId)
    {
        DossierId = dossierId;
    }
}







namespace GuotDossierImportation.Application.Commands;

using GuotDossierImportation.Application.Common.Interfaces;
using System;

public class DeleteCommandeCommand : ICommand<bool>
{
    public Guid Id { get; set; }
} 
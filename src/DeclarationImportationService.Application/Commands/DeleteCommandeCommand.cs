namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using System;

public class DeleteCommandeCommand : ICommand<bool>
{
    public Guid Id { get; set; }
} 
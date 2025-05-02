namespace GuotDossierImportation.Application.Commands;

using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Application.Common.Exceptions;
using GuotDossierImportation.Domain.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

public class DeleteCommandeCommandHandler : ICommandHandler<DeleteCommandeCommand, bool>
{
    private readonly ICommandeRepository _repository;

    public DeleteCommandeCommandHandler(ICommandeRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteCommandeCommand command, CancellationToken cancellationToken)
    {
        using var transaction = await _repository.BeginTransactionAsync();
        try
        {
            var commande = await _repository.GetByIdWithDetailsAsync(command.Id);
            if (commande == null)
                throw new NotFoundException("Commande", command.Id);

            await _repository.DeleteAsync(command.Id);
            await _repository.SaveChangesAsync();
            return true;
        }
        catch
        {
            await _repository.SaveChangesAsync();
            throw;
        }
    }
} 
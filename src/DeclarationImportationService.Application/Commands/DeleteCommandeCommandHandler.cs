namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.Common.Exceptions;
using DeclarationImportationService.Domain.Interfaces;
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
        return await _repository.ExecuteInTransactionAsync(async () =>
        {
            var commande = await _repository.GetByIdWithDetailsAsync(command.Id);
            if (commande == null)
                throw new NotFoundException("Commande", command.Id);

            await _repository.DeleteAsync(command.Id);
            await _repository.SaveChangesAsync();
            return true;
        });
    }
} 
using DeclarationImportationService.Application.Interfaces;
using MassTransit;
using ReferentielService.Contracts;

namespace DeclarationImportationService.Infrastructure.Messaging.Consumers;

public sealed class PaysReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<PaysCreated>,
    IConsumer<PaysUpdated>,
    IConsumer<PaysDeleted>
{
    public Task Consume(ConsumeContext<PaysCreated> context) =>
        sync.InsertPaysAsync(
            context.Message.PaysId,
            context.Message.Code,
            context.Message.Nom,
            context.Message.Actif,
            context.CancellationToken);

    public Task Consume(ConsumeContext<PaysUpdated> context) =>
        sync.UpsertPaysAsync(
            context.Message.PaysId,
            context.Message.Code,
            context.Message.Nom,
            context.Message.Actif,
            context.CancellationToken);

    public Task Consume(ConsumeContext<PaysDeleted> context) =>
        sync.DeletePaysAsync(context.Message.PaysId, context.CancellationToken);
}

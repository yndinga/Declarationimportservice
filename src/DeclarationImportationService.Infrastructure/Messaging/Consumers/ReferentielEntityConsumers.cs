using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Models.Referentiel;
using MassTransit;
using ReferentielService.Contracts;
using RouteEntity = DeclarationImportationService.Domain.Models.Referentiel.Route;

namespace DeclarationImportationService.Infrastructure.Messaging.Consumers;

public sealed class AeroportReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<AeroportCreated>, IConsumer<AeroportUpdated>, IConsumer<AeroportDeleted>
{
    public Task Consume(ConsumeContext<AeroportCreated> c) => ReferentielConsumerHelpers.Insert<Aeroport>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<AeroportUpdated> c) => ReferentielConsumerHelpers.Upsert<Aeroport>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<AeroportDeleted> c) => ReferentielConsumerHelpers.Delete<Aeroport>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class BureauDouanesReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<BureauDouanesCreated>, IConsumer<BureauDouanesUpdated>, IConsumer<BureauDouanesDeleted>
{
    public Task Consume(ConsumeContext<BureauDouanesCreated> c) => ReferentielConsumerHelpers.Insert<BureauDouanes>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<BureauDouanesUpdated> c) => ReferentielConsumerHelpers.Upsert<BureauDouanes>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<BureauDouanesDeleted> c) => ReferentielConsumerHelpers.Delete<BureauDouanes>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class CarnetAdresseReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<CarnetAdresseCreated>, IConsumer<CarnetAdresseUpdated>, IConsumer<CarnetAdresseDeleted>
{
    public Task Consume(ConsumeContext<CarnetAdresseCreated> c) => ReferentielConsumerHelpers.Insert<CarnetAdresse>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<CarnetAdresseUpdated> c) => ReferentielConsumerHelpers.Upsert<CarnetAdresse>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<CarnetAdresseDeleted> c) => ReferentielConsumerHelpers.Delete<CarnetAdresse>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class CategorieTarifaireReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<CategorieTarifaireCreated>, IConsumer<CategorieTarifaireUpdated>, IConsumer<CategorieTarifaireDeleted>
{
    public Task Consume(ConsumeContext<CategorieTarifaireCreated> c) => ReferentielConsumerHelpers.Insert<CategorieTarifaire>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<CategorieTarifaireUpdated> c) => ReferentielConsumerHelpers.Upsert<CategorieTarifaire>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<CategorieTarifaireDeleted> c) => ReferentielConsumerHelpers.Delete<CategorieTarifaire>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class ChapitreTarifaireReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<ChapitreTarifaireCreated>, IConsumer<ChapitreTarifaireUpdated>, IConsumer<ChapitreTarifaireDeleted>
{
    public Task Consume(ConsumeContext<ChapitreTarifaireCreated> c) => ReferentielConsumerHelpers.Insert<ChapitreTarifaire>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<ChapitreTarifaireUpdated> c) => ReferentielConsumerHelpers.Upsert<ChapitreTarifaire>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<ChapitreTarifaireDeleted> c) => ReferentielConsumerHelpers.Delete<ChapitreTarifaire>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class CorridorReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<CorridorCreated>, IConsumer<CorridorUpdated>, IConsumer<CorridorDeleted>
{
    public Task Consume(ConsumeContext<CorridorCreated> c) => ReferentielConsumerHelpers.Insert<Corridor>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<CorridorUpdated> c) => ReferentielConsumerHelpers.Upsert<Corridor>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<CorridorDeleted> c) => ReferentielConsumerHelpers.Delete<Corridor>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class DepartementReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<DepartementCreated>, IConsumer<DepartementUpdated>, IConsumer<DepartementDeleted>
{
    public Task Consume(ConsumeContext<DepartementCreated> c) => ReferentielConsumerHelpers.Insert<Departement>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<DepartementUpdated> c) => ReferentielConsumerHelpers.Upsert<Departement>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<DepartementDeleted> c) => ReferentielConsumerHelpers.Delete<Departement>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class DeviseReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<DeviseCreated>, IConsumer<DeviseUpdated>, IConsumer<DeviseDeleted>
{
    public Task Consume(ConsumeContext<DeviseCreated> c) => ReferentielConsumerHelpers.Insert<Devise>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<DeviseUpdated> c) => ReferentielConsumerHelpers.Upsert<Devise>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<DeviseDeleted> c) => ReferentielConsumerHelpers.Delete<Devise>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class EtatReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<EtatCreated>, IConsumer<EtatUpdated>, IConsumer<EtatDeleted>
{
    public Task Consume(ConsumeContext<EtatCreated> c) => ReferentielConsumerHelpers.Insert<Etat>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<EtatUpdated> c) => ReferentielConsumerHelpers.Upsert<Etat>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<EtatDeleted> c) => ReferentielConsumerHelpers.Delete<Etat>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class DivisionTarifaireReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<DivisionTarifaireCreated>, IConsumer<DivisionTarifaireUpdated>, IConsumer<DivisionTarifaireDeleted>
{
    public Task Consume(ConsumeContext<DivisionTarifaireCreated> c) => ReferentielConsumerHelpers.Insert<DivisionTarifaire>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<DivisionTarifaireUpdated> c) => ReferentielConsumerHelpers.Upsert<DivisionTarifaire>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<DivisionTarifaireDeleted> c) => ReferentielConsumerHelpers.Delete<DivisionTarifaire>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class IncotermReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<IncotermCreated>, IConsumer<IncotermUpdated>, IConsumer<IncotermDeleted>
{
    public Task Consume(ConsumeContext<IncotermCreated> c) => ReferentielConsumerHelpers.Insert<Incoterm>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<IncotermUpdated> c) => ReferentielConsumerHelpers.Upsert<Incoterm>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<IncotermDeleted> c) => ReferentielConsumerHelpers.Delete<Incoterm>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class IncotermsModeDeTransportsReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<IncotermsModeDeTransportsCreated>, IConsumer<IncotermsModeDeTransportsUpdated>, IConsumer<IncotermsModeDeTransportsDeleted>
{
    public Task Consume(ConsumeContext<IncotermsModeDeTransportsCreated> c) => ReferentielConsumerHelpers.Insert<IncotermModule>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<IncotermsModeDeTransportsUpdated> c) => ReferentielConsumerHelpers.Upsert<IncotermModule>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<IncotermsModeDeTransportsDeleted> c) => ReferentielConsumerHelpers.Delete<IncotermModule>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class ModeDeTransportsReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<ModeDeTransportsCreated>, IConsumer<ModeDeTransportsUpdated>, IConsumer<ModeDeTransportsDeleted>
{
    public Task Consume(ConsumeContext<ModeDeTransportsCreated> c) => ReferentielConsumerHelpers.Insert<ModeDeTransport>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<ModeDeTransportsUpdated> c) => ReferentielConsumerHelpers.Upsert<ModeDeTransport>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<ModeDeTransportsDeleted> c) => ReferentielConsumerHelpers.Delete<ModeDeTransport>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class PortReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<PortCreated>, IConsumer<PortUpdated>, IConsumer<PortDeleted>
{
    public Task Consume(ConsumeContext<PortCreated> c) => ReferentielConsumerHelpers.Insert<Port>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<PortUpdated> c) => ReferentielConsumerHelpers.Upsert<Port>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<PortDeleted> c) => ReferentielConsumerHelpers.Delete<Port>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class PositionTarifaireReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<PositionTarifaireCreated>, IConsumer<PositionTarifaireUpdated>, IConsumer<PositionTarifaireDeleted>
{
    public Task Consume(ConsumeContext<PositionTarifaireCreated> c) => ReferentielConsumerHelpers.Insert<PositionTarifaire>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<PositionTarifaireUpdated> c) => ReferentielConsumerHelpers.Upsert<PositionTarifaire>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<PositionTarifaireDeleted> c) => ReferentielConsumerHelpers.Delete<PositionTarifaire>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class RouteReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<RouteCreated>, IConsumer<RouteUpdated>, IConsumer<RouteDeleted>
{
    public Task Consume(ConsumeContext<RouteCreated> c) => ReferentielConsumerHelpers.Insert<RouteEntity>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<RouteUpdated> c) => ReferentielConsumerHelpers.Upsert<RouteEntity>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<RouteDeleted> c) => ReferentielConsumerHelpers.Delete<RouteEntity>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class RouteNationaleReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<RouteNationaleCreated>, IConsumer<RouteNationaleUpdated>, IConsumer<RouteNationaleDeleted>
{
    public Task Consume(ConsumeContext<RouteNationaleCreated> c) => ReferentielConsumerHelpers.Insert<RouteNationale>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<RouteNationaleUpdated> c) => ReferentielConsumerHelpers.Upsert<RouteNationale>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<RouteNationaleDeleted> c) => ReferentielConsumerHelpers.Delete<RouteNationale>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class SectionReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<SectionCreated>, IConsumer<SectionUpdated>, IConsumer<SectionDeleted>
{
    public Task Consume(ConsumeContext<SectionCreated> c) => ReferentielConsumerHelpers.Insert<Section>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<SectionUpdated> c) => ReferentielConsumerHelpers.Upsert<Section>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<SectionDeleted> c) => ReferentielConsumerHelpers.Delete<Section>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class SectionTarifaireReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<SectionTarifaireCreated>, IConsumer<SectionTarifaireUpdated>, IConsumer<SectionTarifaireDeleted>
{
    public Task Consume(ConsumeContext<SectionTarifaireCreated> c) => ReferentielConsumerHelpers.Insert<SectionTarifaire>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<SectionTarifaireUpdated> c) => ReferentielConsumerHelpers.Upsert<SectionTarifaire>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<SectionTarifaireDeleted> c) => ReferentielConsumerHelpers.Delete<SectionTarifaire>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class TauxDeChangeReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<TauxDeChangeCreated>, IConsumer<TauxDeChangeUpdated>, IConsumer<TauxDeChangeDeleted>
{
    public Task Consume(ConsumeContext<TauxDeChangeCreated> c) => ReferentielConsumerHelpers.Insert<TauxDeChange>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<TauxDeChangeUpdated> c) => ReferentielConsumerHelpers.Upsert<TauxDeChange>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<TauxDeChangeDeleted> c) => ReferentielConsumerHelpers.Delete<TauxDeChange>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class TronconReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<TronconCreated>, IConsumer<TronconUpdated>, IConsumer<TronconDeleted>
{
    public Task Consume(ConsumeContext<TronconCreated> c) => ReferentielConsumerHelpers.Insert<Troncon>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<TronconUpdated> c) => ReferentielConsumerHelpers.Upsert<Troncon>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<TronconDeleted> c) => ReferentielConsumerHelpers.Delete<Troncon>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class TypeTransportReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<TypeTransportCreated>, IConsumer<TypeTransportUpdated>, IConsumer<TypeTransportDeleted>
{
    public Task Consume(ConsumeContext<TypeTransportCreated> c) => ReferentielConsumerHelpers.Insert<TypeTransport>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<TypeTransportUpdated> c) => ReferentielConsumerHelpers.Upsert<TypeTransport>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<TypeTransportDeleted> c) => ReferentielConsumerHelpers.Delete<TypeTransport>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class UniteDeChargementReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<UniteDeChargementCreated>, IConsumer<UniteDeChargementUpdated>, IConsumer<UniteDeChargementDeleted>
{
    public Task Consume(ConsumeContext<UniteDeChargementCreated> c) => ReferentielConsumerHelpers.Insert<UniteDeChargement>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<UniteDeChargementUpdated> c) => ReferentielConsumerHelpers.Upsert<UniteDeChargement>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<UniteDeChargementDeleted> c) => ReferentielConsumerHelpers.Delete<UniteDeChargement>(sync, c.Message.Id, c.CancellationToken);
}

public sealed class UniteStatistiqueReferentielConsumer(IReferentielSyncService sync) :
    IConsumer<UniteStatistiqueCreated>, IConsumer<UniteStatistiqueUpdated>, IConsumer<UniteStatistiqueDeleted>
{
    public Task Consume(ConsumeContext<UniteStatistiqueCreated> c) => ReferentielConsumerHelpers.Insert<UniteStatistique>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<UniteStatistiqueUpdated> c) => ReferentielConsumerHelpers.Upsert<UniteStatistique>(sync, c.Message.Id, c.Message.PayloadJson, c.CancellationToken);
    public Task Consume(ConsumeContext<UniteStatistiqueDeleted> c) => ReferentielConsumerHelpers.Delete<UniteStatistique>(sync, c.Message.Id, c.CancellationToken);
}

using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace DeclarationImportationService.API.Observability;

internal static class DeclarationTelemetry
{
    public const string ActivitySourceName = "GUOT.Declaration";
    public const string MeterName = "GUOT.Declaration";

    public static readonly ActivitySource ActivitySource = new(ActivitySourceName);
    public static readonly Meter Meter = new(MeterName);

    private static readonly Counter<long> DossierOperations =
        Meter.CreateCounter<long>(
            "guot.declaration.dossier.operations",
            unit: "{operation}",
            description: "Nombre d'operations metier realisees sur les dossiers de declaration.");

    private static readonly Counter<long> DossierFailures =
        Meter.CreateCounter<long>(
            "guot.declaration.dossier.failures",
            unit: "{failure}",
            description: "Nombre d'echecs des operations metier sur les dossiers de declaration.");

    public static void RecordDossierOperation(string operation)
    {
        DossierOperations.Add(1, new KeyValuePair<string, object?>("operation", operation));
        Activity.Current?.SetTag("guot.declaration.operation", operation);
        Activity.Current?.SetStatus(ActivityStatusCode.Ok);
    }

    public static void RecordDossierFailure(string operation, Exception exception)
    {
        DossierFailures.Add(
            1,
            new KeyValuePair<string, object?>("operation", operation),
            new KeyValuePair<string, object?>("exception.type", exception.GetType().Name));

        Activity.Current?.SetTag("guot.declaration.operation", operation);
        Activity.Current?.SetTag("error.type", exception.GetType().FullName);
        Activity.Current?.SetStatus(ActivityStatusCode.Error, exception.Message);
    }

    public static void SetDossier(Guid dossierId)
    {
        Activity.Current?.SetTag("dossier.id", dossierId.ToString());
    }
}

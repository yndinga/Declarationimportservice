using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Infrastructure.Messaging.Consumers;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DeclarationImportationService.Infrastructure.Messaging;

public static class MassTransitConfiguration
{
    public static IServiceCollection AddReferentielMessaging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ReferentielMessagingOptions>(
            configuration.GetSection(ReferentielMessagingOptions.SectionName));
        services.PostConfigure<ReferentielMessagingOptions>(opts =>
        {
            var merged = ReferentielMessagingOptions.Bind(configuration);
            opts.RabbitMq = merged.RabbitMq;
            if (!string.IsNullOrWhiteSpace(merged.ReferentielServiceBaseUrl))
                opts.ReferentielServiceBaseUrl = merged.ReferentielServiceBaseUrl;
        });

        var options = ReferentielMessagingOptions.Bind(configuration);

        services.AddScoped<IReferentielSyncService, ReferentielSyncService>();

        services.AddHttpClient(ReferentielInitialSyncHostedService.HttpClientName, client =>
        {
            client.Timeout = TimeSpan.FromMinutes(2);
        });

        if (!options.Enabled)
            return services;

        if (options.InitialSyncOnStartup)
            services.AddHostedService<ReferentielInitialSyncHostedService>();

        services.AddMassTransit(x =>
        {
            x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("DeclarationImportationService", false));

            x.AddConsumer<PaysReferentielConsumer>();
            x.AddConsumer<AeroportReferentielConsumer>();
            x.AddConsumer<BureauDouanesReferentielConsumer>();
            x.AddConsumer<CarnetAdresseReferentielConsumer>();
            x.AddConsumer<CategorieTarifaireReferentielConsumer>();
            x.AddConsumer<ChapitreTarifaireReferentielConsumer>();
            x.AddConsumer<CorridorReferentielConsumer>();
            x.AddConsumer<DepartementReferentielConsumer>();
            x.AddConsumer<DeviseReferentielConsumer>();
            x.AddConsumer<EtatReferentielConsumer>();
            x.AddConsumer<DivisionTarifaireReferentielConsumer>();
            x.AddConsumer<IncotermReferentielConsumer>();
            x.AddConsumer<IncotermsModeDeTransportsReferentielConsumer>();
            x.AddConsumer<ModeDeTransportsReferentielConsumer>();
            x.AddConsumer<PortReferentielConsumer>();
            x.AddConsumer<PositionTarifaireReferentielConsumer>();
            x.AddConsumer<RouteReferentielConsumer>();
            x.AddConsumer<RouteNationaleReferentielConsumer>();
            x.AddConsumer<SectionReferentielConsumer>();
            x.AddConsumer<SectionTarifaireReferentielConsumer>();
            x.AddConsumer<TauxDeChangeReferentielConsumer>();
            x.AddConsumer<TronconReferentielConsumer>();
            x.AddConsumer<TypeTransportReferentielConsumer>();
            x.AddConsumer<UniteDeChargementReferentielConsumer>();
            x.AddConsumer<UniteStatistiqueReferentielConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                var mq = options.RabbitMq;
                cfg.Host(mq.Host, (ushort)mq.Port, "/", h =>
                {
                    h.Username(mq.User);
                    h.Password(mq.Password);
                });

                cfg.ConfigureEndpoints(context);
                cfg.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
            });
        });

        return services;
    }
}

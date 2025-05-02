using AutoMapper;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Application.Commands;
using GuotDossierImportation.Domain.Models;
using System;

namespace GuotDossierImportation.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        ConfigureDossierMappings();
        ConfigureCommandeMappings();
        ConfigureLigneCommandeMappings();
        ConfigureTransportMappings();
        ConfigureCommandeDetailMappings();
    }

    private void ConfigureDossierMappings()
    {
        CreateMap<CreateDossierDto, CreateDossierCommand>();
        CreateMap<Dossier, DossierDto>();
        CreateMap<DossierDto, Dossier>();
    }

    private void ConfigureCommandeMappings()
    {
        CreateMap<Commande, CommandeDto>();
        CreateMap<CommandeDto, Commande>();
        CreateMap<CreateCommandeDto, CreateCommandeCommand>();
        CreateMap<UpdateCommandeDto, UpdateCommandeCommand>();
    }

    private void ConfigureLigneCommandeMappings()
    {
        CreateMap<LignesCommande, LignesCommandeDto>();
        CreateMap<LignesCommandeDto, LignesCommande>();
        CreateMap<CreateLignesCommandeDto, CreateLignesCommandeCommand>();
        CreateMap<CreateLignesCommandeCommand, LignesCommande>()
            .ForMember(dest => dest.ID, opt => opt.Ignore())
            .ForMember(dest => dest.NoLigne, opt => opt.Ignore())
            .ForMember(dest => dest.Commande, opt => opt.Ignore())
            .ForMember(dest => dest.CreerLe, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifierLe, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.CreerPar, opt => opt.MapFrom(src => "System"))
            .ForMember(dest => dest.ModifierPar, opt => opt.MapFrom(src => "System"));
    }

    private void ConfigureTransportMappings()
    {
        CreateMap<Maritime, MaritimeDto>();
        CreateMap<MaritimeDto, Maritime>();
        CreateMap<Aerien, AerienDto>();
        CreateMap<AerienDto, Aerien>();
        CreateMap<Routier, RoutierDto>();
        CreateMap<RoutierDto, Routier>();
        CreateMap<Fluvial, FluvialDto>();
        CreateMap<FluvialDto, Fluvial>();
    }

    private void ConfigureCommandeDetailMappings()
    {
        ConfigureCommandeToDetailDtoMapping();
        ConfigureDetailDtoToCommandeMapping();
    }

    private void ConfigureCommandeToDetailDtoMapping()
    {
        CreateMap<Commande, CommandeDetailDto>()
            .ForMember(dest => dest.PortEmbarquement, opt => opt.MapFrom(src => GetMaritimePort(src, m => m.PortEmbarquement)))
            .ForMember(dest => dest.PortDebarquement, opt => opt.MapFrom(src => GetMaritimePort(src, m => m.PortDebarquement)))
            .ForMember(dest => dest.AeroportEmbarquement, opt => opt.MapFrom(src => GetAerienPort(src, a => a.AeroportEmbarquement)))
            .ForMember(dest => dest.AeroportDebarquement, opt => opt.MapFrom(src => GetAerienPort(src, a => a.AeroportDebarquement)))
            .ForMember(dest => dest.RouteNationale, opt => opt.MapFrom(src => GetRoutierRoute(src)))
            .ForMember(dest => dest.FleuveEmbarquement, opt => opt.MapFrom(src => GetFluvialPort(src, f => f.FleuveEmbarquement)))
            .ForMember(dest => dest.FleuveDebarquement, opt => opt.MapFrom(src => GetFluvialPort(src, f => f.FleuveDebarquement)));
    }

    private void ConfigureDetailDtoToCommandeMapping()
    {
        CreateMap<CommandeDetailDto, Commande>()
            .ForMember(dest => dest.Maritime, opt => opt.MapFrom((src, dest) => CreateMaritime(src, dest)))
            .ForMember(dest => dest.Aerien, opt => opt.MapFrom((src, dest) => CreateAerien(src, dest)))
            .ForMember(dest => dest.Routier, opt => opt.MapFrom((src, dest) => CreateRoutier(src, dest)))
            .ForMember(dest => dest.Fluvial, opt => opt.MapFrom((src, dest) => CreateFluvial(src, dest)));
    }

    private static Guid? GetMaritimePort(Commande src, Func<Maritime, Guid> portSelector)
    {
        return src.Maritime != null ? portSelector(src.Maritime) : null;
    }

    private static Guid? GetAerienPort(Commande src, Func<Aerien, Guid> portSelector)
    {
        return src.Aerien != null ? portSelector(src.Aerien) : null;
    }

    private static Guid? GetRoutierRoute(Commande src)
    {
        return src.Routier?.RouteNationale;
    }

    private static Guid? GetFluvialPort(Commande src, Func<Fluvial, Guid> portSelector)
    {
        return src.Fluvial != null ? portSelector(src.Fluvial) : null;
    }

    private static Maritime? CreateMaritime(CommandeDetailDto src, Commande dest)
    {
        if (src.PortEmbarquement == null && src.PortDebarquement == null) return null;
        
        return new Maritime 
        { 
            CommandeId = src.ID,
            PortEmbarquement = src.PortEmbarquement ?? Guid.Empty,
            PortDebarquement = src.PortDebarquement ?? Guid.Empty,
            CreerLe = dest.Maritime?.CreerLe ?? DateTime.Now,
            ModifierLe = DateTime.Now
        };
    }

    private static Aerien? CreateAerien(CommandeDetailDto src, Commande dest)
    {
        if (src.AeroportEmbarquement == null && src.AeroportDebarquement == null) return null;
        
        return new Aerien 
        { 
            CommandeId = src.ID,
            AeroportEmbarquement = src.AeroportEmbarquement ?? Guid.Empty,
            AeroportDebarquement = src.AeroportDebarquement ?? Guid.Empty,
            CreerLe = dest.Aerien?.CreerLe ?? DateTime.Now,
            ModifierLe = DateTime.Now
        };
    }

    private static Routier? CreateRoutier(CommandeDetailDto src, Commande dest)
    {
        if (src.RouteNationale == null) return null;
        
        return new Routier 
        { 
            CommandeId = src.ID,
            RouteNationale = src.RouteNationale.Value,
            CreerLe = dest.Routier?.CreerLe ?? DateTime.Now,
            ModifierLe = DateTime.Now
        };
    }

    private static Fluvial? CreateFluvial(CommandeDetailDto src, Commande dest)
    {
        if (src.FleuveEmbarquement == null && src.FleuveDebarquement == null) return null;
        
        return new Fluvial 
        { 
            CommandeId = src.ID,
            FleuveEmbarquement = src.FleuveEmbarquement ?? Guid.Empty,
            FleuveDebarquement = src.FleuveDebarquement ?? Guid.Empty,
            CreerLe = dest.Fluvial?.CreerLe ?? DateTime.Now,
            ModifierLe = DateTime.Now
        };
    }
} 
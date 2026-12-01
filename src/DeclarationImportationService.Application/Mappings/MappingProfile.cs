using AutoMapper;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Application.Commands;

namespace DeclarationImportationService.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapping Dossier
            CreateMap<Dossier, DossierDto>()
                .ForMember(dest => dest.ModeDeTransportSecondaire, opt => opt.MapFrom(src =>
                    src.ModeSecondaire != null ? src.ModeSecondaire.CodeModeTransport : null))
                .ForMember(dest => dest.Commandes, opt => opt.MapFrom(src => src.Commandes));
            CreateMap<CreateDossierDto, Dossier>();
            CreateMap<DossierDto, Dossier>()
                .ForMember(dest => dest.Multimodal, opt => opt.Ignore())
                .ForMember(dest => dest.ModeSecondaire, opt => opt.Ignore())
                .ForMember(dest => dest.Commandes, opt => opt.Ignore());
            CreateMap<CreateDossierCommand, Dossier>()
                .ForMember(dest => dest.Multimodal, opt => opt.Ignore())
                .ForMember(dest => dest.ModeSecondaire, opt => opt.Ignore())
                .ForMember(dest => dest.Etat, opt => opt.MapFrom(_ => 42))
                .ForMember(dest => dest.Regime, opt => opt.MapFrom(src => src.Regime != null ? src.Regime.Trim().ToUpperInvariant() : "DI"))
                .ForMember(dest => dest.OCRE, opt => opt.Ignore())
                .ForMember(dest => dest.PCRE, opt => opt.Ignore())
                .ForMember(dest => dest.DateDebut, opt => opt.Ignore())
                .ForMember(dest => dest.DateFin, opt => opt.Ignore());

            // Mapping Commande vers CommandeDetailDto
            CreateMap<Commande, CommandeDetailDto>()
                .ForMember(dest => dest.LignesCommandes, opt => opt.MapFrom(src => src.LignesCommandes))
                .ForMember(dest => dest.PortEmbarquement, opt => opt.MapFrom(src => src.Maritime != null ? src.Maritime.PortEmbarquement : null))
                .ForMember(dest => dest.PortDebarquement, opt => opt.MapFrom(src => src.Maritime != null ? src.Maritime.PortDebarquement : null))
                .ForMember(dest => dest.AeroportEmbarquement, opt => opt.MapFrom(src => src.Aerien != null ? src.Aerien.AeroportEmbarquement : null))
                .ForMember(dest => dest.AeroportDebarquement, opt => opt.MapFrom(src => src.Aerien != null ? src.Aerien.AeroportDebarquement : null))
                .ForMember(dest => dest.RouteNationale, opt => opt.MapFrom(src => src.Routier != null ? src.Routier.RouteNationale : null))
                .ForMember(dest => dest.FleuveEmbarquement, opt => opt.MapFrom(src => src.Fluvial != null ? src.Fluvial.FleuveEmbarquement : null))
                .ForMember(dest => dest.FleuveDebarquement, opt => opt.MapFrom(src => src.Fluvial != null ? src.Fluvial.FleuveDebarquement : null));

            // Mapping Commande vers CommandeDto
            CreateMap<Commande, CommandeDto>()
                .ForMember(dest => dest.LignesCommandes, opt => opt.MapFrom(src => src.LignesCommandes))
                .ForMember(dest => dest.PortEmbarquement, opt => opt.MapFrom(src => src.Maritime != null ? src.Maritime.PortEmbarquement : null))
                .ForMember(dest => dest.PortDebarquement, opt => opt.MapFrom(src => src.Maritime != null ? src.Maritime.PortDebarquement : null))
                .ForMember(dest => dest.AeroportEmbarquement, opt => opt.MapFrom(src => src.Aerien != null ? src.Aerien.AeroportEmbarquement : null))
                .ForMember(dest => dest.AeroportDebarquement, opt => opt.MapFrom(src => src.Aerien != null ? src.Aerien.AeroportDebarquement : null))
                .ForMember(dest => dest.RouteNationale, opt => opt.MapFrom(src => src.Routier != null ? src.Routier.RouteNationale : null))
                .ForMember(dest => dest.FleuveEmbarquement, opt => opt.MapFrom(src => src.Fluvial != null ? src.Fluvial.FleuveEmbarquement : null))
                .ForMember(dest => dest.FleuveDebarquement, opt => opt.MapFrom(src => src.Fluvial != null ? src.Fluvial.FleuveDebarquement : null));

            CreateMap<CreateCommandeDto, Commande>()
                .ForMember(dest => dest.Dossier, opt => opt.Ignore())
                .ForMember(dest => dest.LignesCommandes, opt => opt.Ignore())
                .ForMember(dest => dest.Maritime, opt => opt.Ignore())
                .ForMember(dest => dest.Aerien, opt => opt.Ignore())
                .ForMember(dest => dest.Routier, opt => opt.Ignore())
                .ForMember(dest => dest.Fluvial, opt => opt.Ignore());
            CreateMap<CommandeDto, Commande>()
                .ForMember(dest => dest.Dossier, opt => opt.Ignore())
                .ForMember(dest => dest.LignesCommandes, opt => opt.Ignore())
                .ForMember(dest => dest.Maritime, opt => opt.Ignore())
                .ForMember(dest => dest.Aerien, opt => opt.Ignore())
                .ForMember(dest => dest.Routier, opt => opt.Ignore())
                .ForMember(dest => dest.Fluvial, opt => opt.Ignore());
            CreateMap<CommandeDetailDto, Commande>()
                .ForMember(dest => dest.Dossier, opt => opt.Ignore())
                .ForMember(dest => dest.LignesCommandes, opt => opt.Ignore())
                .ForMember(dest => dest.Maritime, opt => opt.Ignore())
                .ForMember(dest => dest.Aerien, opt => opt.Ignore())
                .ForMember(dest => dest.Routier, opt => opt.Ignore())
                .ForMember(dest => dest.Fluvial, opt => opt.Ignore());

            // Mapping CreateCommandeCommand
            CreateMap<CreateCommandeCommand, Commande>()
                .ForMember(dest => dest.ID, opt => opt.Ignore())
                .ForMember(dest => dest.Dossier, opt => opt.Ignore())
                .ForMember(dest => dest.LignesCommandes, opt => opt.Ignore())
                .ForMember(dest => dest.Maritime, opt => opt.Ignore())
                .ForMember(dest => dest.Aerien, opt => opt.Ignore())
                .ForMember(dest => dest.Routier, opt => opt.Ignore())
                .ForMember(dest => dest.Fluvial, opt => opt.Ignore())
                .ForMember(dest => dest.CreerLe, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.ModifierLe, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.CreerPar, opt => opt.MapFrom(src => src.CreerPar ?? "System"))
                .ForMember(dest => dest.ModifierPar, opt => opt.MapFrom(src => src.ModifierPar ?? "System"));

            // Mapping LignesCommande
            CreateMap<LignesCommande, LignesCommandeDto>();
            CreateMap<LignesCommandeDto, LignesCommande>();

            // Mapping Transports
            CreateMap<Maritime, MaritimeDto>();
            CreateMap<MaritimeDto, Maritime>();

            CreateMap<Aerien, AerienDto>();
            CreateMap<AerienDto, Aerien>();

            CreateMap<Routier, RoutierDto>();
            CreateMap<RoutierDto, Routier>();

            CreateMap<Fluvial, FluvialDto>();
            CreateMap<FluvialDto, Fluvial>();

            // Mapping CreateCommandeDto vers CreateCommandeCommand
            CreateMap<CreateCommandeDto, CreateCommandeCommand>();
            CreateMap<CreateDossierDto, CreateDossierCommand>();
        }
    }
}

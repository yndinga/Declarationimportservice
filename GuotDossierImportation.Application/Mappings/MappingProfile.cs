using AutoMapper;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Domain.Models;
using GuotDossierImportation.Application.Commands;

namespace GuotDossierImportation.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapping Dossier
            CreateMap<Dossier, DossierDto>()
                .ForMember(dest => dest.Commandes, opt => opt.MapFrom(src => src.Commandes));
            CreateMap<CreateDossierDto, Dossier>();
            CreateMap<DossierDto, Dossier>();
            CreateMap<CreateDossierCommand, Dossier>();

            // Mapping Commande vers CommandeDetailDto
            CreateMap<Commande, CommandeDetailDto>()
                .ForMember(dest => dest.LignesCommandes, opt => opt.MapFrom(src => src.LignesCommandes))
                .ForMember(dest => dest.PortEmbarquement, opt => opt.MapFrom((src, dest) => src.Maritime?.PortEmbarquement))
                .ForMember(dest => dest.PortDebarquement, opt => opt.MapFrom((src, dest) => src.Maritime?.PortDebarquement))
                .ForMember(dest => dest.AeroportEmbarquement, opt => opt.MapFrom((src, dest) => src.Aerien?.AeroportEmbarquement))
                .ForMember(dest => dest.AeroportDebarquement, opt => opt.MapFrom((src, dest) => src.Aerien?.AeroportDebarquement))
                .ForMember(dest => dest.RouteNationale, opt => opt.MapFrom((src, dest) => src.Routier?.RouteNationale))
                .ForMember(dest => dest.FleuveEmbarquement, opt => opt.MapFrom((src, dest) => src.Fluvial?.FleuveEmbarquement))
                .ForMember(dest => dest.FleuveDebarquement, opt => opt.MapFrom((src, dest) => src.Fluvial?.FleuveDebarquement));

            CreateMap<CreateCommandeDto, Commande>();
            CreateMap<CommandeDto, Commande>();

            // Mapping CreateCommandeCommand
            CreateMap<CreateCommandeCommand, Commande>()
                .ForMember(dest => dest.ID, opt => opt.Ignore())
                .ForMember(dest => dest.Dossier, opt => opt.Ignore())
                .ForMember(dest => dest.LignesCommandes, opt => opt.Ignore())
                .ForMember(dest => dest.Maritime, opt => opt.Ignore())
                .ForMember(dest => dest.Aerien, opt => opt.Ignore())
                .ForMember(dest => dest.Routier, opt => opt.Ignore())
                .ForMember(dest => dest.Fluvial, opt => opt.Ignore())
                .ForMember(dest => dest.FretFCFA, opt => opt.MapFrom(src => src.FretFCFA.HasValue ? (long?)src.FretFCFA.Value : null))
                .ForMember(dest => dest.AutresChargesFCFA, opt => opt.MapFrom(src => src.AutresChargesFCFA.HasValue ? (long?)src.AutresChargesFCFA.Value : null))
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
        }
    }
}

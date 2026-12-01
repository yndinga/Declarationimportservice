using AutoMapper;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Application.Commands;
using DeclarationImportationService.Domain.Models;
using System;

namespace DeclarationImportationService.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        ConfigureDossierMappings();
        ConfigureCommandeMappings();
        ConfigureLigneCommandeMappings();
        ConfigureTransportMappings();
        ConfigureDetailDtoToCommandeMapping();
        ConfigureCommandeTransportOutputMappings();
    }

    private void ConfigureCommandeTransportOutputMappings()
    {
        CreateMap<Commande, CommandeDetailDto>()
            .ForMember(dest => dest.LignesCommandes, opt => opt.MapFrom(src => src.LignesCommandes))
            .ForMember(dest => dest.PortEmbarquement, opt => opt.MapFrom(src => src.Maritime != null ? src.Maritime.PortEmbarquement : null))
            .ForMember(dest => dest.PortDebarquement, opt => opt.MapFrom(src => src.Maritime != null ? src.Maritime.PortDebarquement : null))
            .ForMember(dest => dest.AeroportEmbarquement, opt => opt.MapFrom(src => src.Aerien != null ? src.Aerien.AeroportEmbarquement : null))
            .ForMember(dest => dest.AeroportDebarquement, opt => opt.MapFrom(src => src.Aerien != null ? src.Aerien.AeroportDebarquement : null))
            .ForMember(dest => dest.RouteNationale, opt => opt.MapFrom(src => src.Routier != null ? src.Routier.RouteNationale : null))
            .ForMember(dest => dest.FleuveEmbarquement, opt => opt.MapFrom(src => src.Fluvial != null ? src.Fluvial.FleuveEmbarquement : null))
            .ForMember(dest => dest.FleuveDebarquement, opt => opt.MapFrom(src => src.Fluvial != null ? src.Fluvial.FleuveDebarquement : null));
    }

    private void ConfigureDossierMappings()
    {
        CreateMap<CreateDossierDto, CreateDossierCommand>()
            .ForMember(dest => dest.Transitaire, opt => opt.MapFrom(src => src.Transitaire))
            .ForMember(dest => dest.ImportateurNom, opt => opt.MapFrom(src => src.ImportateurNom))
            .ForMember(dest => dest.ImportateurAdresse, opt => opt.MapFrom(src => src.ImportateurAdresse))
            .ForMember(dest => dest.ImportateurPays, opt => opt.MapFrom(src => src.ImportateurPays))
            .ForMember(dest => dest.ImportateurNIU, opt => opt.MapFrom(src => src.ImportateurNIU))
            .ForMember(dest => dest.ImportateurCoordonnees, opt => opt.MapFrom(src => src.ImportateurCoordonnees))
            .ForMember(dest => dest.ImportateurRaisonSociale, opt => opt.MapFrom(src => src.ImportateurRaisonSociale))
            .ForMember(dest => dest.ImportateurNoRC, opt => opt.MapFrom(src => src.ImportateurNoRC))
            .ForMember(dest => dest.ImportateurNoCodeActivite, opt => opt.MapFrom(src => src.ImportateurNoCodeActivite))
            .ForMember(dest => dest.ExportateurNom, opt => opt.MapFrom(src => src.ExportateurNom))
            .ForMember(dest => dest.ExportateurAdresse, opt => opt.MapFrom(src => src.ExportateurAdresse))
            .ForMember(dest => dest.ExportateurPays, opt => opt.MapFrom(src => src.ExportateurPays))
            .ForMember(dest => dest.ExportateurCoordonnees, opt => opt.MapFrom(src => src.ExportateurCoordonnees))
            .ForMember(dest => dest.ExportateurRaisonSociale, opt => opt.MapFrom(src => src.ExportateurRaisonSociale))
            .ForMember(dest => dest.NotifierSMS, opt => opt.MapFrom(src => src.NotifierSMS))
            .ForMember(dest => dest.Regime, opt => opt.MapFrom(src => src.Regime))
            .ForMember(dest => dest.Departement, opt => opt.MapFrom(src => src.Departement))
            .ForMember(dest => dest.ModeDeTransport, opt => opt.MapFrom(src => src.ModeDeTransport));
        CreateMap<Dossier, DossierDto>()
            .ForMember(dest => dest.ModeDeTransportSecondaire, opt => opt.MapFrom(src =>
                src.ModeSecondaire != null ? src.ModeSecondaire.CodeModeTransport : null))
            .ForMember(dest => dest.Transitaire, opt => opt.MapFrom(src => src.Transitaire));
        CreateMap<DossierDto, Dossier>()
            .ForMember(dest => dest.Multimodal, opt => opt.Ignore())
            .ForMember(dest => dest.ModeSecondaire, opt => opt.Ignore())
            .ForMember(dest => dest.Transitaire, opt => opt.MapFrom(src => src.Transitaire))
            .ForMember(dest => dest.Commandes, opt => opt.Ignore());
    }

    private void ConfigureCommandeMappings()
    {
        CreateMap<Commande, CommandeDto>()
            .ForMember(dest => dest.LignesCommandes, opt => opt.MapFrom(src => src.LignesCommandes))
            .ForMember(dest => dest.PortEmbarquement, opt => opt.MapFrom(src => src.Maritime != null ? src.Maritime.PortEmbarquement : null))
            .ForMember(dest => dest.PortDebarquement, opt => opt.MapFrom(src => src.Maritime != null ? src.Maritime.PortDebarquement : null))
            .ForMember(dest => dest.AeroportEmbarquement, opt => opt.MapFrom(src => src.Aerien != null ? src.Aerien.AeroportEmbarquement : null))
            .ForMember(dest => dest.AeroportDebarquement, opt => opt.MapFrom(src => src.Aerien != null ? src.Aerien.AeroportDebarquement : null))
            .ForMember(dest => dest.RouteNationale, opt => opt.MapFrom(src => src.Routier != null ? src.Routier.RouteNationale : null))
            .ForMember(dest => dest.FleuveEmbarquement, opt => opt.MapFrom(src => src.Fluvial != null ? src.Fluvial.FleuveEmbarquement : null))
            .ForMember(dest => dest.FleuveDebarquement, opt => opt.MapFrom(src => src.Fluvial != null ? src.Fluvial.FleuveDebarquement : null));
        CreateMap<CommandeDto, Commande>()
            .ForMember(dest => dest.Dossier, opt => opt.Ignore())
            .ForMember(dest => dest.LignesCommandes, opt => opt.Ignore())
            .ForMember(dest => dest.Maritime, opt => opt.Ignore())
            .ForMember(dest => dest.Aerien, opt => opt.Ignore())
            .ForMember(dest => dest.Routier, opt => opt.Ignore())
            .ForMember(dest => dest.Fluvial, opt => opt.Ignore());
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
            // Corriger ou supprimer les mappings problématiques ici si besoin
            ;
    }

    private void ConfigureDetailDtoToCommandeMapping()
    {
        CreateMap<CommandeDetailDto, Commande>()
            .ForMember(dest => dest.Dossier, opt => opt.Ignore())
            .ForMember(dest => dest.LignesCommandes, opt => opt.Ignore())
            .ForMember(dest => dest.Maritime, opt => opt.Ignore())
            .ForMember(dest => dest.Aerien, opt => opt.Ignore())
            .ForMember(dest => dest.Routier, opt => opt.Ignore())
            .ForMember(dest => dest.Fluvial, opt => opt.Ignore())
            // Corriger ou supprimer les mappings problématiques ici si besoin
            ;
    }
} 

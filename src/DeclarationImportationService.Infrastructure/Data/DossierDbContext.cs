using System;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Commons;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Domain.Models.Referentiel;
using Microsoft.EntityFrameworkCore;

namespace DeclarationImportationService.Infrastructure.Data;

public class DossierDbContext : DbContext
{
    private readonly ICurrentUserService _currentUser;

    /// <summary>Point d'accès unique : dossiers (Commandes, Dossiers, …) et référentiel (Pays, Devises, …).</summary>
    public DossierDbSets Sets => new(this);

    public DossierDbContext(
        DbContextOptions<DossierDbContext> options,
        ICurrentUserService currentUser)
        : base(options)
    {
        _currentUser = currentUser;
    }

    public override int SaveChanges()
    {
        ApplyAuditFields();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditFields()
    {
        var userName = _currentUser.UserName;
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseModel>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.CreerLe == default)
                    {
                        entry.Entity.CreerLe = now;
                    }

                    entry.Entity.CreerPar = userName;
                    break;
                case EntityState.Modified:
                    entry.Entity.ModifierLe = now;
                    entry.Entity.ModifierPar = userName;
                    break;
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Tables métier : noms au pluriel pour compatibilité avec bases existantes (Dossiers, Commandes, etc.)
        modelBuilder.Entity<Dossier>().ToTable("Dossiers");
        modelBuilder.Entity<Commande>().ToTable("Commandes");
        modelBuilder.Entity<LignesCommande>().ToTable("LignesCommandes");
        modelBuilder.Entity<Aerien>().ToTable("Aeriens");
        modelBuilder.Entity<Fluvial>().ToTable("Fluvials");
        modelBuilder.Entity<Maritime>().ToTable("Maritimes");
        modelBuilder.Entity<VisaDossier>().ToTable("VisaDossiers");
        modelBuilder.Entity<Document>().ToTable("Documents");
        // Routiers inchangé

        modelBuilder.Entity<Commande>(entity =>
        {
            entity.Property(e => e.MasseBrute)
                .HasColumnType("decimal(18,5)");

            entity.Property(e => e.MasseNette)
                .HasColumnType("decimal(18,5)");

            entity.Property(e => e.ValeurDevise)
                .HasColumnType("decimal(18,5)");

            entity.Property(e => e.ValeurFCFA)
                .HasColumnType("decimal(18,5)");

            entity.Property(e => e.Volume)
                .HasColumnType("decimal(18,5)");

            entity.Property(e => e.AutresChargesDevise).HasColumnType("decimal(18,5)");
            entity.Property(e => e.AutresChargesFCFA).HasColumnType("decimal(18,5)");
            entity.Property(e => e.AssuranceDevise).HasColumnType("decimal(18,5)");
            entity.Property(e => e.AssuranceFCFA).HasColumnType("decimal(18,5)");
            entity.Property(e => e.FretDevise).HasColumnType("decimal(18,5)");
            entity.Property(e => e.FretFCFA).HasColumnType("decimal(18,5)");

            // Configuration des champs nvarchar
            entity.Property(e => e.NoFacture).HasColumnType("nvarchar(250)");
            entity.Property(e => e.Intitule).HasColumnType("nvarchar(250)");
            entity.Property(e => e.UniteDeChargement).HasColumnType("nvarchar(20)");
            entity.Property(e => e.DestinationFinale).HasColumnType("nvarchar(250)");
            entity.Property(e => e.DomicilAgence).HasColumnType("nvarchar(250)");
            entity.Property(e => e.DomicilNoCompte).HasColumnType("nvarchar(250)");
        });

        modelBuilder.Entity<Dossier>()
       .HasIndex(d => d.NoDossier)
       .IsUnique();

        modelBuilder.Entity<Dossier>()
            .Property(d => d.Transitaire)
            .HasColumnType("nvarchar(20)");

        // Suppression de la contrainte d'unicité sur DossierId
        modelBuilder.Entity<Commande>()
       .HasIndex(d => d.DossierId);

        // Configuration des relations pour LignesCommande
        modelBuilder.Entity<LignesCommande>(entity =>
        {
            entity.HasOne(l => l.Commande)
                  .WithMany(c => c.LignesCommandes)
                  .HasForeignKey(l => l.CommandeId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.MasseBrute).HasColumnType("decimal(18,5)");
            entity.Property(e => e.MasseNette).HasColumnType("decimal(18,5)");
            entity.Property(e => e.Volume).HasColumnType("decimal(18,5)");
            entity.Property(e => e.Quantite).HasColumnType("decimal(18,5)");
            entity.Property(e => e.PrixUnitaire).HasColumnType("decimal(18,5)");
            entity.Property(e => e.ValeurDevise).HasColumnType("decimal(18,5)");
            entity.Property(e => e.ValeurFCFA).HasColumnType("decimal(18,5)");

            // Configuration des champs nvarchar
            entity.Property(e => e.Designation).HasColumnType("nvarchar(250)");
            entity.Property(e => e.Marque).HasColumnType("nvarchar(250)");
            entity.Property(e => e.Colisage).HasColumnType("nvarchar(250)");
        });

        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Commande>()
           .HasOne(c => c.Maritime)
           .WithOne(m => m.Commande)
           .HasForeignKey<Maritime>(m => m.CommandeId);

        modelBuilder.Entity<Commande>()
            .HasOne(c => c.Aerien)
            .WithOne(a => a.Commande)
            .HasForeignKey<Aerien>(a => a.CommandeId);

        modelBuilder.Entity<Commande>()
            .HasOne(c => c.Routier)
            .WithOne(t => t.Commande)
            .HasForeignKey<Routier>(t => t.CommandeId);

        modelBuilder.Entity<Commande>()
            .HasOne(c => c.Fluvial)
            .WithOne(f => f.Commande)
            .HasForeignKey<Fluvial>(f => f.CommandeId);

        // Liaisons Commande → Référentiel (colonnes existantes = FK par code)
        modelBuilder.Entity<Commande>()
            .HasOne(c => c.DeviseRef)
            .WithMany()
            .HasForeignKey(c => c.Devise)
            .HasPrincipalKey(d => d.Code)
            .IsRequired(false);
        modelBuilder.Entity<Commande>()
            .HasOne(c => c.IncotermRef)
            .WithMany()
            .HasForeignKey(c => c.Incoterm)
            .HasPrincipalKey(i => i.Code)
            .IsRequired(false);
        modelBuilder.Entity<Commande>()
            .HasOne(c => c.BureauDouaneRef)
            .WithMany()
            .HasForeignKey(c => c.BureauDouane)
            .HasPrincipalKey(b => b.Code)
            .IsRequired(false);
        modelBuilder.Entity<Commande>()
            .HasOne(c => c.UniteDeChargementRef)
            .WithMany()
            .HasForeignKey(c => c.UniteDeChargement)
            .HasPrincipalKey(u => u.Code)
            .IsRequired(false);
        modelBuilder.Entity<Commande>()
            .HasOne(c => c.PaysProvenanceRef)
            .WithMany()
            .HasForeignKey(c => c.PaysProvenance)
            .HasPrincipalKey(p => p.Code)
            .IsRequired(false);
        modelBuilder.Entity<Commande>()
            .HasOne(c => c.PaysDebarquementRef)
            .WithMany()
            .HasForeignKey(c => c.PaysDebarquement)
            .HasPrincipalKey(p => p.Code)
            .IsRequired(false);
        modelBuilder.Entity<Commande>()
            .HasOne(c => c.PaysDestinationRef)
            .WithMany()
            .HasForeignKey(c => c.PaysDestination)
            .HasPrincipalKey(p => p.Code)
            .IsRequired(false);

        // Liaisons Dossier → Référentiel
        modelBuilder.Entity<Dossier>()
            .Property(d => d.ModeDeTransport)
            .HasColumnName("ModeDeTransport")
            .HasColumnType("nvarchar(3)");

        modelBuilder.Entity<Dossier>()
            .Property(d => d.OCRE)
            .HasColumnType("nvarchar(10)")
            .HasDefaultValue(string.Empty);

        modelBuilder.Entity<Dossier>()
            .HasOne(d => d.DepartementRef)
            .WithMany()
            .HasForeignKey(d => d.Departement)
            .HasPrincipalKey(x => x.Code)
            .IsRequired(false);
        modelBuilder.Entity<Dossier>()
            .HasOne(d => d.ModeDeTransportRef)
            .WithMany()
            .HasForeignKey(d => d.ModeDeTransport)
            .HasPrincipalKey(m => m.Code)
            .IsRequired(false);
        modelBuilder.Entity<Dossier>()
            .HasOne(d => d.ImportateurPaysRef)
            .WithMany()
            .HasForeignKey(d => d.ImportateurPays)
            .HasPrincipalKey(p => p.Code)
            .IsRequired(false);
        modelBuilder.Entity<Dossier>()
            .HasOne(d => d.ExportateurPaysRef)
            .WithMany()
            .HasForeignKey(d => d.ExportateurPays)
            .HasPrincipalKey(p => p.Code)
            .IsRequired(false);

        // Liaisons LignesCommande → Référentiel
        modelBuilder.Entity<LignesCommande>()
            .HasOne(l => l.UniteStatistiqueRef)
            .WithMany()
            .HasForeignKey(l => l.UniteStatistique)
            .HasPrincipalKey(u => u.Code)
            .IsRequired(false);
        modelBuilder.Entity<LignesCommande>()
            .HasOne(l => l.PaysOrigineRef)
            .WithMany()
            .HasForeignKey(l => l.PaysOrigine)
            .HasPrincipalKey(p => p.Code)
            .IsRequired(false);

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Description).IsRequired().HasMaxLength(255);
            entity.Property(d => d.ObjectKey).IsRequired().HasMaxLength(500);
            entity.Property(d => d.ContentType).HasMaxLength(100);

            entity.HasOne(d => d.Dossier)
                .WithMany()
                .HasForeignKey(d => d.DossierId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Commande)
                .WithMany()
                .HasForeignKey(d => d.CommandeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(d => d.DossierId);
            entity.HasIndex(d => d.CommandeId);
        });

        // Entités référentiel : PK = Id, Code = champ unique (index unique), Id auto-généré
        ConfigureReferentielId<Pays>(modelBuilder, e => e.HasIndex(p => p.Code).IsUnique());
        modelBuilder.Entity<Departement>(e =>
        {
            e.HasIndex(d => d.Code).IsUnique();
            e.HasData(GetDepartementsSeed());
            e.Property(x => x.Id).ValueGeneratedOnAdd().HasValueGenerator<ReferentielGuidValueGenerator>();
        });
        ConfigureReferentielId<Corridor>(modelBuilder, e => e.HasIndex(c => c.Code).IsUnique());
        ConfigureReferentielId<RouteNationale>(modelBuilder, e => e.HasIndex(r => r.Code).IsUnique());
        ConfigureReferentielId<Route>(modelBuilder, e => e.HasIndex(r => r.Code).IsUnique());
        ConfigureReferentielId<Troncon>(modelBuilder, e => e.HasIndex(t => t.Code).IsUnique());
        ConfigureReferentielId<Section>(modelBuilder, e => e.HasIndex(s => s.Code).IsUnique());
        ConfigureReferentielId<CarnetAdresse>(modelBuilder, _ => { });
        ConfigureReferentielId<Port>(modelBuilder, e => e.HasIndex(p => p.Code).IsUnique());
        ConfigureReferentielId<Aeroport>(modelBuilder, e => e.HasIndex(a => a.Code).IsUnique());
        ConfigureReferentielId<ModeDeTransport>(modelBuilder, e => e.HasIndex(m => m.Code).IsUnique());
        ConfigureReferentielId<TypeTransport>(modelBuilder, e => e.HasIndex(t => t.Code).IsUnique());
        ConfigureReferentielId<UniteDeChargement>(modelBuilder, e => e.HasIndex(u => u.Code).IsUnique());
        ConfigureReferentielId<UniteStatistique>(modelBuilder, e => e.HasIndex(u => u.Code).IsUnique());
        ConfigureReferentielId<SectionTarifaire>(modelBuilder, e => e.HasIndex(s => s.Code).IsUnique());
        ConfigureReferentielId<ChapitreTarifaire>(modelBuilder, e => e.HasIndex(c => c.Code).IsUnique());
        ConfigureReferentielId<DivisionTarifaire>(modelBuilder, e => e.HasIndex(d => d.Code).IsUnique());
        ConfigureReferentielId<CategorieTarifaire>(modelBuilder, e => e.HasIndex(c => c.Code).IsUnique());
        ConfigureReferentielId<PositionTarifaire>(modelBuilder, e => e.HasIndex(p => p.Code).IsUnique());
        ConfigureReferentielId<Incoterm>(modelBuilder, e => e.HasIndex(i => i.Code).IsUnique());

        modelBuilder.Entity<IncotermModule>(e =>
        {
            e.ToTable("IncotermsModeDeTransports");
            e.HasOne(im => im.Incoterm)
                .WithMany(i => i.IncotermModules)
                .HasForeignKey(im => im.IncotermId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(im => im.ModeDeTransport)
                .WithMany()
                .HasForeignKey(im => im.ModeDeTransportId)
                .OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.Id).ValueGeneratedOnAdd().HasValueGenerator<ReferentielGuidValueGenerator>();
        });

        ConfigureReferentielId<BureauDouanes>(modelBuilder, e =>
        {
            e.HasIndex(b => b.Code).IsUnique();
            e.HasOne(b => b.ModeDeTransport)
                .WithMany()
                .HasForeignKey(b => b.ModeDeTransportId)
                .OnDelete(DeleteBehavior.SetNull);
        });
        ConfigureReferentielId<Devise>(modelBuilder, e => e.HasIndex(d => d.Code).IsUnique());
        ConfigureReferentielId<Etat>(modelBuilder, e => e.HasIndex(x => x.CodeEcran).IsUnique());
        ConfigureReferentielId<TauxDeChange>(modelBuilder, _ => { });

        // Référentiel : certaines relations Guid->Id ignorées (pas de FK en base pour celles-ci).
        modelBuilder.Entity<Troncon>().Ignore(t => t.Corridor).Ignore(t => t.Route);
        modelBuilder.Entity<DivisionTarifaire>().Ignore(d => d.Chapitre);
        modelBuilder.Entity<TauxDeChange>().Ignore(t => t.Devise);
    }

    private static void ConfigureReferentielId<T>(ModelBuilder modelBuilder, Action<Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T>> configure) where T : class
    {
        modelBuilder.Entity<T>(e =>
        {
            e.Property("Id").ValueGeneratedOnAdd().HasValueGenerator<ReferentielGuidValueGenerator>();
            configure(e);
        });
    }

    private static Departement[] GetDepartementsSeed()
    {
        var created = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        const string sys = "System";
        return
        [
            new Departement { Id = Guid.Parse("3062EC69-2049-4AF8-9E9A-078ACA8ADC0A"), Code = "DJL", Nom = "DJOUE-LEFINI", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("FAADF3B6-C26E-41B6-BCB6-1EF5347D65B6"), Code = "CUO", Nom = "Cuvette-Ouest", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("F80E1215-400A-4F23-89B7-495E073BB9BA"), Code = "SAN", Nom = "Sangha", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("D13ADE94-BFF6-4B49-B15D-6C15FC3F67A6"), Code = "BOU", Nom = "Bouenza", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("6C4076A5-88B9-4D62-8A4C-6C7799C7851F"), Code = "NKA", Nom = "NKENI-ALIMA", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("4D7CC6EE-12B2-4C6B-A0FF-7EF2C935CD69"), Code = "LEK", Nom = "Lékoumou", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("CDC5F6A8-CD85-4FF2-A304-8649250C7004"), Code = "NIA", Nom = "Niari", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("3F987782-2D8E-473A-B192-8C0D74169CE7"), Code = "KOU", Nom = "Kouilou", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("93DAFD21-293D-4AD4-9587-95253696F9D8"), Code = "CGO", Nom = "CONGO-OUBANGUI", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("BC5FE015-B1E3-4F56-A2C5-A9B859B75C4F"), Code = "BZV", Nom = "Brazzaville", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("72B41FC4-B5AC-4D35-B192-B05BE41B98A2"), Code = "CUV", Nom = "Cuvette", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("748DE4BF-2EB2-4DE4-96E9-B30708C1435F"), Code = "PNR", Nom = "Pointe-Noire", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("C64D2F9E-89A3-4C68-8201-C3D081AA98B1"), Code = "POO", Nom = "Pool", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("A1994431-E256-4694-A5A6-E51E07ABBEAB"), Code = "LIK", Nom = "Likouala", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new Departement { Id = Guid.Parse("2E29EDE3-98DA-45D2-89CE-FB0A9754B368"), Code = "PLA", Nom = "Plateaux", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
        ];
    }
}

/// <summary>Expose tous les DbSet (dossiers + référentiel) via un seul point d'accès.</summary>
public class DossierDbSets
{
    private readonly DossierDbContext _context;

    public DossierDbSets(DossierDbContext context) => _context = context;

    // 1. Noyau : Dossiers → Commandes → LignesCommandes, VisaDossiers
    public DbSet<Dossier> Dossiers => _context.Set<Dossier>();
    public DbSet<VisaDossier> VisaDossiers => _context.Set<VisaDossier>();
    public DbSet<Document> Documents => _context.Set<Document>();
    public DbSet<Commande> Commandes => _context.Set<Commande>();
    public DbSet<LignesCommande> LignesCommandes => _context.Set<LignesCommande>();

    // 2. Modes de transport (au service des Commandes)
    public DbSet<Maritime> Maritimes => _context.Set<Maritime>();
    public DbSet<Aerien> Aeriens => _context.Set<Aerien>();
    public DbSet<Routier> Routiers => _context.Set<Routier>();
    public DbSet<Fluvial> Fluvials => _context.Set<Fluvial>();

    // 3. Référentiel (au service du noyau)
    public DbSet<Pays> Pays => _context.Set<Pays>();
    public DbSet<Departement> Departments => _context.Set<Departement>();
    public DbSet<Corridor> Corridors => _context.Set<Corridor>();
    public DbSet<RouteNationale> RoutesNationales => _context.Set<RouteNationale>();
    public DbSet<Route> Routes => _context.Set<Route>();
    public DbSet<Troncon> Troncons => _context.Set<Troncon>();
    public DbSet<Section> Sections => _context.Set<Section>();
    public DbSet<CarnetAdresse> CarnetAdresses => _context.Set<CarnetAdresse>();
    public DbSet<Port> Ports => _context.Set<Port>();
    public DbSet<Aeroport> Aeroports => _context.Set<Aeroport>();
    public DbSet<ModeDeTransport> Modules => _context.Set<ModeDeTransport>();
    public DbSet<TypeTransport> TypeTransports => _context.Set<TypeTransport>();
    public DbSet<UniteDeChargement> UniteDeChargements => _context.Set<UniteDeChargement>();
    public DbSet<UniteStatistique> UniteStatistiques => _context.Set<UniteStatistique>();
    public DbSet<SectionTarifaire> SectionTariffaires => _context.Set<SectionTarifaire>();
    public DbSet<ChapitreTarifaire> ChapitreTariffaires => _context.Set<ChapitreTarifaire>();
    public DbSet<DivisionTarifaire> DivisionTariffaires => _context.Set<DivisionTarifaire>();
    public DbSet<CategorieTarifaire> CategoriesTariffaires => _context.Set<CategorieTarifaire>();
    public DbSet<PositionTarifaire> PositionTariffaires => _context.Set<PositionTarifaire>();
    public DbSet<Incoterm> Incoterms => _context.Set<Incoterm>();
    public DbSet<IncotermModule> IncotermsModeDeTransports => _context.Set<IncotermModule>();
    public DbSet<IncotermModule> IncotermsModules => IncotermsModeDeTransports;
    public DbSet<BureauDouanes> BureauxDouanes => _context.Set<BureauDouanes>();
    public DbSet<Devise> Devises => _context.Set<Devise>();
    public DbSet<Etat> Etats => _context.Set<Etat>();
    public DbSet<TauxDeChange> TauxDeChanges => _context.Set<TauxDeChange>();
}

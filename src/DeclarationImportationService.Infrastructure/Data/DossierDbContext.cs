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

    /// <summary>Point d'accÃ¨s unique : dossiers (Commandes, Dossiers, â€¦) et rÃ©fÃ©rentiel (Pays, Devises, â€¦).</summary>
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
            if (entry.Entity is VisaDossier)
            {
                continue;
            }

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
        // Tables mÃ©tier : noms au pluriel pour compatibilitÃ© avec bases existantes (Dossiers, Commandes, etc.)
        modelBuilder.Entity<Dossier>().ToTable("Dossiers");
        modelBuilder.Entity<Dossier>().Property(d => d.Multimodal).IsConcurrencyToken().HasDefaultValue(false);
        modelBuilder.Entity<Dossier>().OwnsOne(d => d.ModeSecondaire, mode =>
        {
            mode.ToTable("DiModeSecondaire");
            mode.WithOwner().HasForeignKey(m => m.DossierId);
            mode.HasKey(m => m.DossierId);
            mode.Property(m => m.CodeModeTransport).HasMaxLength(3).IsRequired();
            mode.HasOne<ModeDeTransport>().WithMany()
                .HasForeignKey(m => m.CodeModeTransport).HasPrincipalKey(m => m.Code)
                .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Commande>().ToTable("Commandes");
        modelBuilder.Entity<LignesCommande>().ToTable("LignesCommandes");
        modelBuilder.Entity<Aerien>().ToTable("Aeriens");
        modelBuilder.Entity<Fluvial>().ToTable("Fluvials");
        modelBuilder.Entity<Maritime>().ToTable("Maritimes");
        modelBuilder.Entity<VisaDossier>().ToTable("VisaDossiers");
        modelBuilder.Entity<Document>().ToTable("Documents");
        modelBuilder.Entity<Amendement>().ToTable("Amendements");
        modelBuilder.Entity<AncienDossier>().ToTable("AncienDossiers");
        modelBuilder.Entity<HistoriqueAmendement>().ToTable("HistoriqueAmendements");
        modelBuilder.Entity<VisaAmendement>().ToTable("VisaAmendements");
        // Routiers inchangÃ©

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
            entity.Property(e => e.MotifTransaction).HasColumnType("nvarchar(250)");
            entity.Property(e => e.ModalitesPaiement).HasColumnType("nvarchar(250)");
            entity.Property(e => e.DestinationFinale).HasColumnType("nvarchar(250)");
            entity.Property(e => e.DomicilAgence).HasColumnType("nvarchar(250)");
            entity.Property(e => e.DomicilNoCompte).HasColumnType("nvarchar(250)");
        });

        modelBuilder.Entity<Dossier>()
       .HasIndex(d => d.NoDossier)
       .IsUnique();

        modelBuilder.Entity<Dossier>()
            .Property(d => d.Transitaire)
            .HasColumnType("nvarchar(50)");

        // Suppression de la contrainte d'unicitÃ© sur DossierId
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

        ConfigureAmendementModel(modelBuilder);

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

        // Liaisons Commande â†’ RÃ©fÃ©rentiel (colonnes existantes = FK par code)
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

        // Liaisons Dossier â†’ RÃ©fÃ©rentiel
        modelBuilder.Entity<Dossier>()
            .Property(d => d.ModeDeTransport)
            .HasColumnName("ModeDeTransport")
            .HasColumnType("nvarchar(3)");

        modelBuilder.Entity<Dossier>()
            .Property(d => d.OCRE)
            .HasMaxLength(Dossier.OcreMaxLength)
            .HasColumnType("nvarchar(16)")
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

        // Liaisons LignesCommande â†’ RÃ©fÃ©rentiel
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
            entity.Property(d => d.Date).IsRequired().HasColumnType("datetime2(0)");
            entity.Property(d => d.Reference).IsRequired().HasMaxLength(100);
            entity.Property(d => d.TypeDocument).IsRequired().HasMaxLength(50).HasDefaultValue("PIECE_DECLARATION");
            entity.Property(d => d.Description).IsRequired().HasMaxLength(255);
            entity.Property(d => d.ObjectKey).IsRequired().HasMaxLength(500);
            entity.Property(d => d.ContentType).HasMaxLength(100);

            entity.HasOne(d => d.Dossier)
                .WithMany()
                .HasForeignKey(d => d.DossierId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(d => d.DossierId);
        });

        // EntitÃ©s rÃ©fÃ©rentiel : PK = Id, Code = champ unique (index unique), Id auto-gÃ©nÃ©rÃ©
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
        ConfigureReferentielId<TypeDocument>(modelBuilder, e =>
        {
            e.HasIndex(t => t.Code).IsUnique();
            e.HasData(GetTypesDocumentsSeed());
        });
        ConfigureReferentielId<ModalitesPaiements>(modelBuilder, e => e.HasIndex(m => m.Code).IsUnique());
        ConfigureReferentielId<RelationFournisseur>(modelBuilder, e =>
        {
            e.HasIndex(r => r.Code).IsUnique();
            e.HasData(GetRelationsFournisseurSeed());
        });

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
        });
        ConfigureReferentielId<Devise>(modelBuilder, e => e.HasIndex(d => d.Code).IsUnique());
        ConfigureReferentielId<Etat>(modelBuilder, e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.HasIndex(x => x.CodeEcran).IsUnique();
            e.Property(x => x.Libelle).HasMaxLength(150).IsRequired();
            e.Property(x => x.CodeEcran).HasMaxLength(20).IsRequired();
        });
        ConfigureReferentielId<TauxDeChange>(modelBuilder, _ => { });

        // RÃ©fÃ©rentiel : certaines relations Guid->Id ignorÃ©es (pas de FK en base pour celles-ci).
        modelBuilder.Entity<Troncon>().Ignore(t => t.Corridor).Ignore(t => t.Route);
        modelBuilder.Entity<DivisionTarifaire>().Ignore(d => d.Chapitre);
        modelBuilder.Entity<TauxDeChange>().Ignore(t => t.Devise);
    }

    private static void ConfigureAmendementModel(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Amendement>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.NumeroAmendement).HasMaxLength(50);
            entity.Property(a => a.TypeAmendement).HasColumnType("nvarchar(50)").IsRequired();
            entity.Property(a => a.Motif).HasColumnType("nvarchar(1000)");
            entity.Property(a => a.Observation).HasColumnType("nvarchar(2000)");
            entity.Property(a => a.Prorogation);
            entity.Property(a => a.DateDemande).HasColumnType("datetime2(0)");
            entity.Property(a => a.DateValidation).HasColumnType("datetime2(0)");
            entity.HasIndex(a => a.DossierId);
            entity.HasIndex(a => a.NumeroAmendement).IsUnique().HasFilter("[NumeroAmendement] IS NOT NULL");
            entity.HasOne(a => a.Dossier)
                .WithMany(d => d.Amendements)
                .HasForeignKey(a => a.DossierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AncienDossier>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.NoDossier).HasMaxLength(50);
            entity.Property(a => a.SnapshotJson).HasColumnType("nvarchar(max)").IsRequired();
            entity.HasIndex(a => a.AmendementId).IsUnique();
            entity.HasIndex(a => a.DossierId);
            entity.HasOne(a => a.Amendement)
                .WithOne(a => a.AncienDossier)
                .HasForeignKey<AncienDossier>(a => a.AmendementId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(a => a.Dossier)
                .WithMany()
                .HasForeignKey(a => a.DossierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HistoriqueAmendement>(entity =>
        {
            entity.HasKey(h => h.Id);
            entity.Property(h => h.Action).HasColumnType("nvarchar(100)").IsRequired();
            entity.Property(h => h.Champ).HasColumnType("nvarchar(250)");
            entity.Property(h => h.AncienneValeur).HasColumnType("nvarchar(max)");
            entity.Property(h => h.NouvelleValeur).HasColumnType("nvarchar(max)");
            entity.Property(h => h.Auteur).HasColumnType("nvarchar(250)");
            entity.Property(h => h.DateAction).HasColumnType("datetime2(0)");
            entity.HasIndex(h => h.AmendementId);
            entity.HasOne(h => h.Amendement)
                .WithMany(a => a.Historiques)
                .HasForeignKey(h => h.AmendementId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VisaAmendement>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.Partenaire).HasColumnType("nvarchar(250)");
            entity.Property(v => v.Organisation).HasColumnType("nvarchar(250)");
            entity.Property(v => v.Message).HasColumnType("nvarchar(max)");
            entity.Property(v => v.Licence).HasColumnType("nvarchar(500)");
            entity.Property(v => v.Timestamp).HasColumnType("datetime2(0)");
            entity.Property(v => v.VisaContenue).HasColumnType("nvarchar(max)");
            entity.HasIndex(v => v.AmendementId);
            entity.HasOne(v => v.Amendement)
                .WithMany(a => a.VisaAmendements)
                .HasForeignKey(v => v.AmendementId)
                .OnDelete(DeleteBehavior.Cascade);
        });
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
            new Departement { Id = Guid.Parse("4D7CC6EE-12B2-4C6B-A0FF-7EF2C935CD69"), Code = "LEK", Nom = "LÃ©koumou", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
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

    private static RelationFournisseur[] GetRelationsFournisseurSeed()
    {
        var created = new DateTime(2009, 4, 2, 14, 20, 19, DateTimeKind.Utc);
        var updated = new DateTime(2022, 8, 8, 19, 55, 28, DateTimeKind.Utc);
        const string sys = "System";
        return
        [
            new RelationFournisseur { Id = Guid.Parse("C22C79C9-D0D8-4B73-9517-4C4F02FEC002"), Code = "FILIALE", Description = "Filiale", Actif = true, CreerLe = created, ModifierLe = updated, CreerPar = sys, ModifierPar = sys },
            new RelationFournisseur { Id = Guid.Parse("41B99521-F0D1-4B84-9959-B32522A7B003"), Code = "SUCCURSALE", Description = "Succursale", Actif = true, CreerLe = created, ModifierLe = updated, CreerPar = sys, ModifierPar = sys },
            new RelationFournisseur { Id = Guid.Parse("2AF9C439-C1A7-49E4-9062-4F7A2A2A4004"), Code = "REPRESANTANT", Description = "ReprÃ©sentant", Actif = true, CreerLe = created, ModifierLe = updated, CreerPar = sys, ModifierPar = sys },
            new RelationFournisseur { Id = Guid.Parse("DC914214-1C35-4589-914B-A8E7C65F0005"), Code = "CLIENT ORDINAIRE", Description = "Client Ordinaire", Actif = true, CreerLe = created, ModifierLe = updated, CreerPar = sys, ModifierPar = sys },
        ];
    }

    private static TypeDocument[] GetTypesDocumentsSeed()
    {
        var created = new DateTime(2026, 8, 15, 0, 0, 0, DateTimeKind.Utc);
        const string sys = "System";
        return
        [
            new TypeDocument { Id = Guid.Parse("D0C00001-0000-4000-8000-000000000001"), Code = "FACTURE_FOURNISSEUR", Libelle = "Facture Fournisseur", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00002-0000-4000-8000-000000000002"), Code = "NOTE_COLISSAGE", Libelle = "Note de colissage", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00003-0000-4000-8000-000000000003"), Code = "FACTURE_FRET_FRAIS", Libelle = "Facture Frêt et frais", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00004-0000-4000-8000-000000000004"), Code = "AUTORISATION_CHARGEMENT", Libelle = "Autorisation de chargement", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00005-0000-4000-8000-000000000005"), Code = "ATTESTATION_ASSURANCE", Libelle = "Attestation Assurance", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00006-0000-4000-8000-000000000006"), Code = "LICENCE_IMPORTATION", Libelle = "Licence d'importation", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00007-0000-4000-8000-000000000007"), Code = "ATTESTATION_EXONERATION", Libelle = "Attestation d'exonération", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00008-0000-4000-8000-000000000008"), Code = "ATTESTATION_TAUX_REDUIT", Libelle = "Attestation Taux réduit", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00009-0000-4000-8000-000000000009"), Code = "CERTIFICAT_ORIGINE", Libelle = "Certificat d'origine", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00010-0000-4000-8000-000000000010"), Code = "CARTE_GRISE", Libelle = "Carte Grise", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00011-0000-4000-8000-000000000011"), Code = "CERTIFICAT_PHYTOSANITAIRE", Libelle = "Certificat Phito-Sanitaire", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00012-0000-4000-8000-000000000012"), Code = "INVENTAIRE", Libelle = "Inventaire", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys },
            new TypeDocument { Id = Guid.Parse("D0C00013-0000-4000-8000-000000000013"), Code = "CERTIFICAT_DEMENAGEMENT", Libelle = "Certificat de déménagement", Actif = true, CreerLe = created, ModifierLe = created, CreerPar = sys, ModifierPar = sys }
        ];
    }
}

/// <summary>Expose tous les DbSet (dossiers + rÃ©fÃ©rentiel) via un seul point d'accÃ¨s.</summary>
public class DossierDbSets
{
    private readonly DossierDbContext _context;

    public DossierDbSets(DossierDbContext context) => _context = context;

    // 1. Noyau : Dossiers â†’ Commandes â†’ LignesCommandes, VisaDossiers
    public DbSet<Dossier> Dossiers => _context.Set<Dossier>();
    public DbSet<VisaDossier> VisaDossiers => _context.Set<VisaDossier>();
    public DbSet<Document> Documents => _context.Set<Document>();
    public DbSet<Commande> Commandes => _context.Set<Commande>();
    public DbSet<LignesCommande> LignesCommandes => _context.Set<LignesCommande>();
    public DbSet<Amendement> Amendements => _context.Set<Amendement>();
    public DbSet<AncienDossier> AncienDossiers => _context.Set<AncienDossier>();
    public DbSet<HistoriqueAmendement> HistoriqueAmendements => _context.Set<HistoriqueAmendement>();
    public DbSet<VisaAmendement> VisaAmendements => _context.Set<VisaAmendement>();

    // 2. Modes de transport (au service des Commandes)
    public DbSet<Maritime> Maritimes => _context.Set<Maritime>();
    public DbSet<Aerien> Aeriens => _context.Set<Aerien>();
    public DbSet<Routier> Routiers => _context.Set<Routier>();
    public DbSet<Fluvial> Fluvials => _context.Set<Fluvial>();

    // 3. RÃ©fÃ©rentiel (au service du noyau)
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
    public DbSet<SectionTarifaire> SectionTarifaires => _context.Set<SectionTarifaire>();
    public DbSet<ChapitreTarifaire> ChapitreTarifaires => _context.Set<ChapitreTarifaire>();
    public DbSet<DivisionTarifaire> DivisionTarifaires => _context.Set<DivisionTarifaire>();
    public DbSet<CategorieTarifaire> CategoriesTarifaires => _context.Set<CategorieTarifaire>();
    public DbSet<PositionTarifaire> PositionTarifaires => _context.Set<PositionTarifaire>();
    public DbSet<Incoterm> Incoterms => _context.Set<Incoterm>();
    public DbSet<TypeDocument> TypesDocuments => _context.Set<TypeDocument>();
    public DbSet<ModalitesPaiements> ModalitesPaiements => _context.Set<ModalitesPaiements>();
    public DbSet<RelationFournisseur> RelationsFournisseur => _context.Set<RelationFournisseur>();
    public DbSet<IncotermModule> IncotermsModeDeTransports => _context.Set<IncotermModule>();
    public DbSet<IncotermModule> IncotermsModules => IncotermsModeDeTransports;
    public DbSet<BureauDouanes> BureauxDouanes => _context.Set<BureauDouanes>();
    public DbSet<Devise> Devises => _context.Set<Devise>();
    public DbSet<Etat> Etats => _context.Set<Etat>();
    public DbSet<TauxDeChange> TauxDeChanges => _context.Set<TauxDeChange>();
}





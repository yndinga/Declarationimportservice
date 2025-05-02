using GuotDossierImportation.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace GuotDossierImportation.Infrastructure.Data;

public class DossierDbContext: DbContext
{
    public DbSet<Commande> Commandes { get; set; }
    public DbSet<Dossier> Dossiers { get; set; }
    public DbSet<Maritime> Maritimes { get; set; }
    public DbSet<Aerien> Aeriens { get; set; }
    public DbSet<Routier> Routiers { get; set; }
    public DbSet<Fluvial> Fluvials { get; set; }
    public DbSet<LignesCommande> LignesCommandes { get; set; }

    public DossierDbContext(DbContextOptions<DossierDbContext> options)
            : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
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
            entity.Property(e => e.FretDevise).HasColumnType("decimal(18,5)");
            entity.Property(e => e.FretFCFA).HasColumnType("decimal(18,5)");

            // Configuration des champs nvarchar
            entity.Property(e => e.NoFacture).HasColumnType("nvarchar(250)");
            entity.Property(e => e.Intitule).HasColumnType("nvarchar(250)");
            entity.Property(e => e.DestinationFinale).HasColumnType("nvarchar(250)");
            entity.Property(e => e.DomicilNoCompte).HasColumnType("nvarchar(250)");
        });

        modelBuilder.Entity<Dossier>()
       .HasIndex(d => d.NoDossier)
       .IsUnique();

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
    }
}
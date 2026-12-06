using Microsoft.EntityFrameworkCore;
using GestionMaintenance;

namespace GestionMaintenance.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // =========================================
    // TABLES
    // =========================================

    public DbSet<Equipement> Equipements { get; set; } = null!;
    public DbSet<Technicien> Techniciens { get; set; } = null!;
    public DbSet<ResponsableMaintenance> ResponsablesMaintenance { get; set; } = null!;
    public DbSet<PieceDetachee> PiecesDetachees { get; set; } = null!;
    public DbSet<Intervention> Interventions { get; set; } = null!;
    public DbSet<LignePiece> LignesPieces { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================================
        // PERSONNES : TECHNICIENS ET RESPONSABLES
        // =========================================

        modelBuilder.Entity<Personne>(entity =>
        {
            entity.ToTable("Personnes");

            entity.HasKey(p => p.Id);

            entity.Ignore(p => p.NomComplet);

            // Utiliser la colonne existante dans SQLite
            entity.HasDiscriminator<string>("Discriminator")
                .HasValue<Technicien>("Technicien")
                .HasValue<ResponsableMaintenance>("ResponsableMaintenance");
        });

        // TECHNICIENS
        modelBuilder.Entity<Technicien>(entity =>
        {
            entity.Ignore(t => t.Planning);
        });

        // RESPONSABLES DE MAINTENANCE
        modelBuilder.Entity<ResponsableMaintenance>(entity =>
        {
            entity.Property(r => r.Service)
                .IsRequired();
        });

        // =========================================
        // EQUIPEMENTS
        // =========================================

        modelBuilder.Entity<Equipement>(entity =>
        {
            entity.ToTable("Equipements");

            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.Reference)
                .IsUnique();

            entity.Property(e => e.Reference)
                .IsRequired();

            entity.Property(e => e.Designation)
                .IsRequired();

            // Navigation privée vers les interventions
            entity.Ignore(e => e.Interventions);

            entity.HasMany<Intervention>("_interventions")
                .WithOne(i => i.Equipement)
                .HasForeignKey("EquipementId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.Navigation("_interventions")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        // =========================================
        // PIECES DETACHEES
        // =========================================

        modelBuilder.Entity<PieceDetachee>(entity =>
        {
            entity.ToTable("PiecesDetachees");

            entity.HasKey(p => p.Id);

            entity.HasIndex(p => p.Reference)
                .IsUnique();

            entity.Property(p => p.Reference)
                .IsRequired();

            entity.Property(p => p.Designation)
                .IsRequired();
        });

        // =========================================
        // INTERVENTIONS : HERITAGE TPH
        // =========================================

        modelBuilder.Entity<Intervention>(entity =>
        {
            entity.ToTable("Interventions");

            entity.HasKey(i => i.Id);

            entity.HasDiscriminator<string>("Discriminator")
                .HasValue<InterventionPreventive>("PREVENTIVE")
                .HasValue<InterventionCorrective>("CORRECTIVE");

            // Propriétés calculées
            entity.Ignore(i => i.TypeIntervention);
            entity.Ignore(i => i.CreneauPrevu);
            entity.Ignore(i => i.DureeReelleHeures);
            entity.Ignore(i => i.CoutPieces);
            entity.Ignore(i => i.CoutMainOeuvreReel);
            entity.Ignore(i => i.CoutReel);
            entity.Ignore(i => i.CoutEstime);
            entity.Ignore(i => i.CoutSupplementaire);
            entity.Ignore(i => i.Pieces);

            // Equipement :
            // configuré dans Entity<Equipement> avec _interventions

            // Technicien
            entity.HasOne(i => i.Technicien)
                .WithMany()
                .HasForeignKey("TechnicienId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Responsable de maintenance
            entity.HasOne(i => i.PlanifieePar)
                .WithMany()
                .HasForeignKey("ResponsableMaintenanceId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Lignes de pièces consommées
            entity.HasMany<LignePiece>("_pieces")
                .WithOne()
                .HasForeignKey("InterventionId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.Navigation("_pieces")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        // =========================================
        // INTERVENTION CORRECTIVE
        // =========================================

        modelBuilder.Entity<InterventionCorrective>(entity =>
        {
            entity.Ignore(i => i.HeuresArret);
        });

        // =========================================
        // INTERVENTION PREVENTIVE
        // =========================================

        modelBuilder.Entity<InterventionPreventive>(entity =>
        {
            entity.Ignore(i => i.DateProchaine);
        });

        // =========================================
        // LIGNES DE PIECES
        // =========================================

        modelBuilder.Entity<LignePiece>(entity =>
        {
            entity.ToTable("LignesPieces");

            entity.HasKey(l => l.Id);

            entity.Ignore(l => l.Montant);

            entity.HasOne(l => l.Piece)
                .WithMany()
                .HasForeignKey(l => l.PieceDetacheeId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
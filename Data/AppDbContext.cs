using Microsoft.EntityFrameworkCore;
using ProjetGestionStock.Models;

namespace ProjetGestionStock.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Produit> Produits { get; set; }
        public DbSet<MouvementStock> MouvementsStock { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ── Categorie ──────────────────────────────────────────
            modelBuilder.Entity<Categorie>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Nom)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(c => c.Description)
                      .HasMaxLength(255);
            });

            // ── Produit ────────────────────────────────────────────
            modelBuilder.Entity<Produit>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Nom)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(p => p.Description)
                      .HasMaxLength(500);

                entity.Property(p => p.Prix)
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(p => p.QuantiteEnStock)
                      .HasDefaultValue(0);

                entity.Property(p => p.StockMinimum)
                      .HasDefaultValue(5);

                entity.Property(p => p.DateAjout)
                      .HasDefaultValueSql("GETUTCDATE()");

                // Relation Produit → Categorie (Restrict pour bloquer suppression)
                entity.HasOne(p => p.Categorie)
                      .WithMany(c => c.Produits)
                      .HasForeignKey(p => p.CategorieId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── MouvementStock ─────────────────────────────────────
            modelBuilder.Entity<MouvementStock>(entity =>
            {
                entity.HasKey(m => m.Id);

                entity.Property(m => m.Type)
                      .IsRequired()
                      .HasConversion<string>(); // stocke "Entree" / "Sortie" en DB

                entity.Property(m => m.Quantite)
                      .IsRequired();

                entity.Property(m => m.Date)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(m => m.Motif)
                      .HasMaxLength(255);

                // Relation MouvementStock → Produit (Cascade)
                entity.HasOne(m => m.Produit)
                      .WithMany(p => p.Mouvements)
                      .HasForeignKey(m => m.ProduitId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Seed Data (optionnel) ──────────────────────────────
            modelBuilder.Entity<Categorie>().HasData(
                new Categorie { Id = 1, Nom = "Électronique", Description = "Appareils électroniques" },
                new Categorie { Id = 2, Nom = "Alimentaire", Description = "Produits alimentaires" }
            );
        }
    }
}

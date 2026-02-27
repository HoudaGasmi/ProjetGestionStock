using System.ComponentModel.DataAnnotations;

namespace ProjetGestionStock.Models
{
    public class MouvementStock
    {
        public int Id { get; set; }

        public TypeMouvement Type { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantite { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;

        [MaxLength(255)]
        public string? Motif { get; set; }

        public int ProduitId { get; set; }

        public Produit Produit { get; set; } = null!;
    }
}

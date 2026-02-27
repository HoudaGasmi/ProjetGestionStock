using System.ComponentModel.DataAnnotations;

namespace ProjetGestionStock.Models
{
    public class Produit
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nom { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Prix { get; set; }

        public int QuantiteEnStock { get; set; } = 0;

        public int StockMinimum { get; set; } = 5;

        public DateTime DateAjout { get; set; } = DateTime.UtcNow;

        public int CategorieId { get; set; }

        public Categorie Categorie { get; set; } = null!;
        public ICollection<MouvementStock> Mouvements { get; set; } = new List<MouvementStock>();
    }
}

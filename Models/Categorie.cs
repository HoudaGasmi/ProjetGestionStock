using System.ComponentModel.DataAnnotations;

namespace ProjetGestionStock.Models
{
    public class Categorie
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }

        public ICollection<Produit> Produits { get; set; } = new List<Produit>();
    }
}

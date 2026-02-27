using ProjetGestionStock.Models;

namespace ProjetGestionStock.Services
{
    public interface IProduitService
    {
        Task<IEnumerable<Produit>> GetAllAsync();
        Task<Produit?> GetByIdAsync(int id);
        Task<IEnumerable<Produit>> GetByCategorieAsync(int categorieId);
        Task<IEnumerable<Produit>> SearchByNomAsync(string nom);
        Task<IEnumerable<Produit>> GetStockCritiqueAsync(); // stock < StockMinimum
        Task<Produit> CreateAsync(Produit produit);
        Task<Produit?> UpdateAsync(int id, Produit produit);
        Task<bool> DeleteAsync(int id);
    }
}

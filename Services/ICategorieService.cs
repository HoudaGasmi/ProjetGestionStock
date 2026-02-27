using ProjetGestionStock.Models;

namespace ProjetGestionStock.Services
{
    public interface ICategorieService
    {
        Task<IEnumerable<Categorie>> GetAllAsync();
        Task<Categorie?> GetByIdAsync(int id);
        Task<Categorie> CreateAsync(Categorie categorie);
        Task<Categorie?> UpdateAsync(int id, Categorie categorie);
        Task<bool> DeleteAsync(int id);
    }
}

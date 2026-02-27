using ProjetGestionStock.Models;

namespace ProjetGestionStock.Services
{
    public interface IMouvementStockService
    {
        Task<IEnumerable<MouvementStock>> GetAllAsync();
        Task<IEnumerable<MouvementStock>> GetByProduitAsync(int produitId);
        Task<MouvementStock> EnregistrerMouvementAsync(MouvementStock mouvement);
    }
}

using ProjetGestionStock.Data;
using ProjetGestionStock.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjetGestionStock.Services
{
    public class MouvementStockService : IMouvementStockService
    {
        private readonly AppDbContext _context;

        public MouvementStockService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MouvementStock>> GetAllAsync()
        {
            return await _context.MouvementsStock
                .Include(m => m.Produit)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<MouvementStock>> GetByProduitAsync(int produitId)
        {
            return await _context.MouvementsStock
                .Where(m => m.ProduitId == produitId)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task<MouvementStock> EnregistrerMouvementAsync(MouvementStock mouvement)
        {
            var produit = await _context.Produits.FindAsync(mouvement.ProduitId)
                ?? throw new KeyNotFoundException("Produit introuvable.");

            // Règle métier : stock ne peut pas être négatif
            if (mouvement.Type == TypeMouvement.Sortie)
            {
                if (produit.QuantiteEnStock < mouvement.Quantite)
                    throw new InvalidOperationException("Stock insuffisant pour effectuer cette sortie.");

                produit.QuantiteEnStock -= mouvement.Quantite;
            }
            else
            {
                produit.QuantiteEnStock += mouvement.Quantite;
            }

            _context.MouvementsStock.Add(mouvement);
            await _context.SaveChangesAsync();
            return mouvement;
        }
    }
}

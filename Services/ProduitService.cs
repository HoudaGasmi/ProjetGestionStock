using ProjetGestionStock.Data;
using ProjetGestionStock.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjetGestionStock.Services
{
    public class ProduitService : IProduitService
    {
        private readonly AppDbContext _context;

        public ProduitService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Produit>> GetAllAsync()
        {
            return await _context.Produits.Include(p => p.Categorie).ToListAsync();
        }

        public async Task<Produit?> GetByIdAsync(int id)
        {
            return await _context.Produits
                .Include(p => p.Categorie)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Produit>> GetByCategorieAsync(int categorieId)
        {
            return await _context.Produits
                .Where(p => p.CategorieId == categorieId)
                .Include(p => p.Categorie)
                .ToListAsync();
        }

        public async Task<IEnumerable<Produit>> SearchByNomAsync(string nom)
        {
            return await _context.Produits
                .Where(p => p.Nom.Contains(nom))
                .Include(p => p.Categorie)
                .ToListAsync();
        }

        public async Task<IEnumerable<Produit>> GetStockCritiqueAsync()
        {
            return await _context.Produits
                .Where(p => p.QuantiteEnStock < p.StockMinimum)
                .Include(p => p.Categorie)
                .ToListAsync();
        }

        public async Task<Produit> CreateAsync(Produit produit)
        {
            _context.Produits.Add(produit);
            await _context.SaveChangesAsync();
            return produit;
        }

        public async Task<Produit?> UpdateAsync(int id, Produit produit)
        {
            var existing = await _context.Produits.FindAsync(id);
            if (existing is null) return null;

            existing.Nom = produit.Nom;
            existing.Description = produit.Description;
            existing.Prix = produit.Prix;
            existing.StockMinimum = produit.StockMinimum;
            existing.CategorieId = produit.CategorieId;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit is null) return false;

            _context.Produits.Remove(produit);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

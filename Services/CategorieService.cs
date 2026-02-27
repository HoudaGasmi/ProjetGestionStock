using ProjetGestionStock.Data;
using ProjetGestionStock.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjetGestionStock.Services
{
    public class CategorieService : ICategorieService
    {
        private readonly AppDbContext _context;

        public CategorieService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Categorie>> GetAllAsync()
        {
            return await _context.Categories.Include(c => c.Produits).ToListAsync();
        }

        public async Task<Categorie?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Produits)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Categorie> CreateAsync(Categorie categorie)
        {
            _context.Categories.Add(categorie);
            await _context.SaveChangesAsync();
            return categorie;
        }

        public async Task<Categorie?> UpdateAsync(int id, Categorie categorie)
        {
            var existing = await _context.Categories.FindAsync(id);
            if (existing is null) return null;

            existing.Nom = categorie.Nom;
            existing.Description = categorie.Description;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var categorie = await _context.Categories
                .Include(c => c.Produits)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categorie is null) return false;

            // Règle métier : bloquer si des produits existent
            if (categorie.Produits.Any())
                throw new InvalidOperationException("Impossible de supprimer une catégorie contenant des produits.");

            _context.Categories.Remove(categorie);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

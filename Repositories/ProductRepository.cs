using Microsoft.EntityFrameworkCore;
using KT.Data;
using KT.Models;
using KT.Repositories.Interfaces;

namespace KT.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAll() =>
            await _context.Products.ToListAsync();

        public async Task<Product?> GetById(int id) =>
            await _context.Products.FindAsync(id);

        public async Task Add(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p != null)
            {
                _context.Products.Remove(p);
                await _context.SaveChangesAsync();
            }
        }
    }
}

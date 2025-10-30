using KT.Models;
using KT.Repositories.Interfaces;
using KT.Services.Interfaces;

namespace KT.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Product>> GetAll() => _repo.GetAll();
        public Task<Product?> GetById(int id) => _repo.GetById(id);
        public Task Create(Product product) => _repo.Add(product);
        public Task Update(Product product) => _repo.Update(product);
        public Task Delete(int id) => _repo.Delete(id);
    }
}

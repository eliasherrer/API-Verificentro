using Microsoft.EntityFrameworkCore;
using test.Context;
using test.Models;

namespace test.Repository
{
    public class ProductRepository : IRepository<Product>
    {

        private StoreContext _context;

        public ProductRepository (StoreContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> Get()
            => await _context.Products.ToListAsync();


        public async Task<Product> GetById(int id)
            => await _context.Products.FindAsync(id);

        public async Task Add(Product product)
            => await _context.Products.AddAsync(product);



        public void Update(Product product)
        {
            _context.Update(product);
        }


        public void Delete(Product product)
            => _context.Remove(product);


        public async Task Save() 
            => await _context.SaveChangesAsync();
    }
}

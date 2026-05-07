using Microsoft.EntityFrameworkCore;
using Test2.Context;
using Test2.Models;

namespace Test2.Repository
{
    public class AutoRepository : IRepository<Auto>
    {
        private VerificentroContext _context;

        public AutoRepository(VerificentroContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Auto>> Get()
            => await _context.Autos.ToListAsync();

        public async Task<Auto> GetById(int entity)
            => await _context.Autos.FindAsync(entity);

        public async Task Add(Auto entity) 
            => await _context.Autos.AddAsync(entity);


        public void Update(Auto entity) 
            => _context.Autos.Update(entity);

        public void Delete(Auto entity)
            => _context.Autos.Remove(entity);

        public async Task Save()
            => await _context.SaveChangesAsync();

    }
}

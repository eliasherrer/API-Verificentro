using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.MicrosoftExtensions;
using Test2.Context;
using Test2.Models;

namespace Test2.Repository
{
    public class PagoRepository : IRepository<Pago>
    {

        private VerificentroContext _context;

        public PagoRepository(VerificentroContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Pago>> Get()
        =>  await _context.Pagos.ToListAsync();



        public async Task<Pago> GetById(int entity)
            => await _context.Pagos.FindAsync(entity);


        public async Task Add(Pago entity) 
            => await _context.Pagos.AddAsync(entity);

        public void Update(Pago entity)
        {
            _context.Pagos.Update(entity);
        }

        public void Delete(Pago entity)
        {
            _context.Pagos.Remove(entity);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}

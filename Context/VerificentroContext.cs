using Microsoft.EntityFrameworkCore;
using Test2.Models;

namespace Test2.Context
{
    public class VerificentroContext : DbContext
    {
        public VerificentroContext(DbContextOptions<VerificentroContext> options) : base (options)
        { }


        public DbSet<Auto> Autos { get; set; }
        public DbSet<Pago> Pagos { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;
using test.Models;

namespace test.Context
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options)  : base (options)
        { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Store> Stores { get; set; }


    }
}

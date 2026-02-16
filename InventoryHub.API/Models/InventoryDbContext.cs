
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.API.Models
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
            : base(options) { }

        public DbSet<Item> Items => Set<Item>();
    }
}

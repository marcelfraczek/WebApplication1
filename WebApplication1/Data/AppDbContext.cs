using Microsoft.EntityFrameworkCore;
using KlienciAppWeb.Models;

namespace KlienciAppWeb.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Klient> Klienci { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}

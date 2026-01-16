using Bilet4.Models;
using Microsoft.EntityFrameworkCore;

namespace Bilet4.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Position> Position { get; set; }

    }
}

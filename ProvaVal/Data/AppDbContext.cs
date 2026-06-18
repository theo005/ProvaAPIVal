using Microsoft.EntityFrameworkCore;
using ProvaVal.Models;

namespace ProvaVal.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Livro> Livros { get; set; }
    }
}

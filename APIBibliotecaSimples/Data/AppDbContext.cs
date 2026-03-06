using APIBibliotecaSimples.Models;
using Microsoft.EntityFrameworkCore;

namespace APIBibliotecaSimples.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<LivroModel> Livros { get; set; }
    }
}

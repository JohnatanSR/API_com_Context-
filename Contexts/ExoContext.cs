using Exo.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Exo.WebApi.Contexts
{
    public class ExoContext : DbContext
    {
        public DbSet<Projeto> Projetos { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Usando SQLite - banco de dados em arquivo (não precisa de servidor)
            optionsBuilder.UseSqlite("Data Source=ExoApi.db");
        }
    }
}


using MarombaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MarombaApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Exercicio> Exercicios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Exercicio>()
                .HasIndex(e => e.Nome)
                .IsUnique(); 
        }
    }
}
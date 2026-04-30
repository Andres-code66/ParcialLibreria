using Microsoft.EntityFrameworkCore;
using ParcialLibreria.Models;

namespace ParcialLibreria.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Libreria> Librerias { get; set; }
        public DbSet<Libro> Libros { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Libreria>().HasData(
                new Libreria { Id = 1, Nombre = "Libreria Central", Direccion = "Calle 10 #5-20", Ciudad = "Medellin" },
                new Libreria { Id = 2, Nombre = "Libreria Norte", Direccion = "Carrera 45 #80-15", Ciudad = "Bogota" }
            );

            modelBuilder.Entity<Libro>().HasData(
                new Libro { Id = 1, IdLibreria = 1, Nombre = "Cien anos de soledad", Tipo = "fisico", Genero = "Novela" },
                new Libro { Id = 2, IdLibreria = 1, Nombre = "Clean Code", Tipo = "digital", Genero = "Tecnologia" },
                new Libro { Id = 3, IdLibreria = 2, Nombre = "Sapiens", Tipo = "fisico", Genero = "Historia" },
                new Libro { Id = 4, IdLibreria = 2, Nombre = "El amor en los tiempos del colera", Tipo = "fisico", Genero = "Novela" }
            );
        }
    }
}

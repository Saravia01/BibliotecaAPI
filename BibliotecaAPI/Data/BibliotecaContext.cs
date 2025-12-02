using Microsoft.EntityFrameworkCore;
using BibliotecaAPI.Models;

namespace BibliotecaAPI.Data
{
  //Heredamos de DbContext (Clase base de Entity Framework Core para trabajar con la base de datos)
  public class BibliotecaContext : DbContext
  {
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options)
    {
    }

    // "Crea una tabla llamada Libros basada en la clase Libro"
    public DbSet<Libro> Libros { get; set; }
    public DbSet<Autor> Autores { get; set; }
    public DbSet<Genero> Generos { get; set; }
  }
}
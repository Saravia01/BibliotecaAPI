using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaAPI.Models
{
  public class Libro
  {
    public int Id { get; set; }
    public string? Titulo { get; set; }
    public int id_Autor { get; set; }
    [ForeignKey("id_Autor")]
    public Autor? Autor { get; set; }
    public int id_Genero { get; set; }
    [ForeignKey("id_Genero")]
    public Genero? Genero { get; set; }
    public int AnioPublicacion { get; set; }
    public bool EstaPrestado { get; set; } = false;
    public bool Activo { get; set; } = true;
  }
}
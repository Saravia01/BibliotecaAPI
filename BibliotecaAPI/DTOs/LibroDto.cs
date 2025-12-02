using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.DTOs
{
  public class LibroDto
  {
    public class InsertLibroDto
    {
      [Required(ErrorMessage = "El título es obligatorio.")]
      [StringLength(100)]
      public string? Titulo { get; set; }
      [Required]
      public int id_Autor { get; set; }
      [Required]
      public int id_Genero { get; set; }

      public int AnioPublicacion { get; set; }
    }

    public class UpdateLibroDto
    {
      [Required]
      public int Id { get; set; }

      [Required(ErrorMessage = "El título es obligatorio.")]
      [StringLength(100)]
      public string? Titulo { get; set; }
      [Required]
      public int id_Autor { get; set; }
      [Required]
      public int id_Genero { get; set; }

      public int AnioPublicacion { get; set; }
      public bool Activo { get; set; }
    }

  }
}
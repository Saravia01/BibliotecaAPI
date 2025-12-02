using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.DTOs
{
  public class GeneroDto
  {
    public class InsertGeneroDto
    {
      [Required(ErrorMessage = "El nombre es obligatorio.")]
      [StringLength(100)]
      public string? Nombre { get; set; }
    }

    public class UpdateGeneroDto
    {
      [Required]
      public int Id { get; set; }

      [Required(ErrorMessage = "El nombre es obligatorio.")]
      [StringLength(100)]
      public string? Nombre { get; set; }
    }
  }
}
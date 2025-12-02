using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.DTOs
{
  public class AutorDto
  {
    public class InsertAutorDto
    {
      [Required(ErrorMessage = "El nombre es obligatorio.")]
      [StringLength(100)]
      public string? Nombre { get; set; }
      [StringLength(100)]
      public string? Apellido { get; set; }

      [StringLength(100)]
      public string? Nacionalidad { get; set; }
    }

    public class UpdateAutorDto
    {
      [Required]
      public int Id { get; set; }

      [Required(ErrorMessage = "El nombre es obligatorio.")]
      [StringLength(100)]
      public string? Nombre { get; set; }
      
      [StringLength(100)]
      public string? Apellido { get; set; }

      [StringLength(100)]
      public string? Nacionalidad { get; set; }
    }
  }
}
using System.Text.Json.Serialization;

namespace BibliotecaAPI.Models
{
  public class Autor
  {
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Nacionalidad { get; set; }

    public bool Activo { get; set; } = true;

    //Relación uno a muchos: Un autor puede tener múltiples libros
    [JsonIgnore]
    public List<Libro>? Libros { get; set; }
  }
}
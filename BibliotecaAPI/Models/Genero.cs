using System.Text.Json.Serialization;

namespace BibliotecaAPI.Models
{
  public class Genero
  {
    public int Id { get; set; }
    public string? Nombre { get; set; }

    public bool Activo { get; set; } = true;

    [JsonIgnore]
    public List<Libro>? Libros { get; set; }
  }
}
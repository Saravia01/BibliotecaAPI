using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaAPI.Data;
using BibliotecaAPI.Models;
using BibliotecaAPI.DTOs;

namespace BibliotecaAPI.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class AutorController : ControllerBase
  {
    private readonly BibliotecaContext _context;
    //Inyección de dependencia del contexto de la base de datos
    public AutorController(BibliotecaContext context)
    {
      _context = context;
    }
    // GET: api/Autor (Obtener todos los autores)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Autor>>> GetAutores()
    {
      return await _context.Autores.ToListAsync();
    }
    [HttpPost]
    public async Task<ActionResult<Autor>> PostAutor(AutorDto.InsertAutorDto model)
    {
      var autor = new Autor
      {
        Nombre = model.Nombre,
        Apellido = model.Apellido,
        Nacionalidad = model.Nacionalidad,
        Activo = true
      };

      _context.Autores.Add(autor);
      await _context.SaveChangesAsync();

      return CreatedAtAction(nameof(GetAutores), new { id = autor.Id }, autor);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> PutAutor(int id, AutorDto.UpdateAutorDto model)
    {
      // 1. Buscamos el autor REAL en la base de datos
      var autorExistente = await _context.Autores.FindAsync(id);

      // 2. Validamos si existe
      if (autorExistente == null)
      {
        return NotFound();
      }

      // 3. Actualizamos los campos permitidos
      autorExistente.Nombre = model.Nombre;
      autorExistente.Apellido = model.Apellido;
      autorExistente.Nacionalidad = model.Nacionalidad;

      // 4. Guardamos los cambios en la base de datos
      await _context.SaveChangesAsync();

      return NoContent();
    }
  }
}
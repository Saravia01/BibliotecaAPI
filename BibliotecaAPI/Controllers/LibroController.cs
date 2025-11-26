using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaAPI.Data;
using BibliotecaAPI.Models;

namespace BibliotecaAPI.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class LibroController : ControllerBase
  {
    private readonly BibliotecaContext _context;
    //Inyección de dependencia del contexto de la base de datos
    public LibroController(BibliotecaContext context)
    {
      _context = context;
    }

    // GET: api/Libro (Obtener todos los libros)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Libro>>> GetLibros()
    {
      return await _context.Libros.ToListAsync();
    }

    // POST: api/Libro (Agregar un nuevo libro)
    [HttpPost]
    public async Task<ActionResult<Libro>> PostLibro(Libro model)
    {
      _context.Libros.Add(model);
      await _context.SaveChangesAsync();

      return CreatedAtAction(nameof(GetLibros), new { id = model.Id }, model);
    }
    [HttpPut("{id}")]
    public async Task<ActionResult>PutLibro(int id, Libro model)
    {
      // 1. Validación de seguridad: ¿El ID de la URL coincide con el del objeto?
      if (id != model.Id)
      {
        return BadRequest();
      }
      // 2. Le decimos a EF: "Oye, este objeto ya existe, pero ha cambiado. Actualízalo."
      _context.Entry(model).State = EntityState.Modified;

      try
      {
        //Intenta guardar los cambios en la base de datos
        await _context.SaveChangesAsync();
      }
      catch (DbUpdateConcurrencyException)
      {
        //Si ocurre un error de concurrencia, verifica si el libro existe
        if (!LibroExists(id))
        {
          return NotFound();
        }
        else
        {
          throw;
        }
      }
      //Retornamos "No Content"(204) para indicar que la actualización fue exitosa pero no hay contenido que devolver
      return NoContent();
    }
    //Metodo auxiliar para verificar si un libro existe
    private bool LibroExists(int id)
    {
      return _context.Libros.Any(e => e.Id == id);
    }
  }
}
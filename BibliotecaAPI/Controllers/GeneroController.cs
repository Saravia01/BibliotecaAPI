using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaAPI.Data;
using BibliotecaAPI.Models;
using BibliotecaAPI.DTOs;

namespace BibliotecaAPI.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class GeneroController : ControllerBase
  {
    private readonly BibliotecaContext _context;
    //Inyección de dependencia del contexto de la base de datos
    public GeneroController(BibliotecaContext context)
    {
      _context = context;
    }
    // GET: api/Genero (Obtener todos los géneros)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Genero>>> GetGeneros()
    {
      return await _context.Generos.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Genero>> PostGenero(GeneroDto.InsertGeneroDto model)
    {
      var genero = new Genero
      {
        Nombre = model.Nombre,
        Activo = true
      };

      _context.Generos.Add(genero);
      await _context.SaveChangesAsync();

      return CreatedAtAction(nameof(GetGeneros), new { id = genero.Id }, genero);
    }
    [HttpPut("{id}")]
    public async Task<ActionResult> PutGenero(int id, GeneroDto.UpdateGeneroDto model)
    {
      // 1. Buscamos el género REAL en la base de datos
      var generoExistente = await _context.Generos.FindAsync(id);

      // 2. Validamos si existe
      if (generoExistente == null)
      {
        return NotFound();
      }

      // 3. Actualizamos los campos permitidos
      generoExistente.Nombre = model.Nombre;

      // 4. Guardamos los cambios en la base de datos
      await _context.SaveChangesAsync();

      return NoContent();
    }
  }
}
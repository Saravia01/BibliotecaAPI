using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaAPI.Data;
using BibliotecaAPI.Models;
using BibliotecaAPI.DTOs;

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
      return await _context.Libros
      .Where(x => x.Activo)
      .Include(x => x.Autor)
      .Include(x => x.Genero)
      .ToListAsync();
    }

    // POST: api/Libro (Agregar un nuevo libro)
    [HttpPost]
    public async Task<ActionResult<Libro>> PostLibro(LibroDto.InsertLibroDto model)
    {
    // 1. Validar Autor
      var autorExiste = await _context.Autores.AnyAsync(x => x.Id == model.id_Autor && x.Activo);
      if (!autorExiste) return BadRequest("El autor no existe");

      // 2. Validar Género (NUEVO)
      var generoExiste = await _context.Generos.AnyAsync(x => x.Id == model.id_Genero && x.Activo);
      if (!generoExiste) return BadRequest("El género no existe");

      // 3. Crear el libro con ambos IDs
      var libro = new Libro
      {
        Titulo = model.Titulo,
        id_Autor = model.id_Autor,
        id_Genero = model.id_Genero, 
        AnioPublicacion = model.AnioPublicacion,
        EstaPrestado = false
     };

      _context.Libros.Add(libro);
      await _context.SaveChangesAsync();

      return CreatedAtAction(nameof(GetLibros), new { id = libro.Id }, libro);
    }
    [HttpPut("{id}")]
    public async Task<ActionResult>PutLibro(int id, Libro model)
    {
      // 1. Buscamos el libro REAL en la base de datos
      var libroExistente = await _context.Libros.FindAsync(id);

       // 2. Validamos si existe
      if (libroExistente == null)
      {
        return NotFound();
      }

      // 3. ACTUALIZACIÓN MANUAL (Mapeo)

      libroExistente.Titulo = model.Titulo;
      libroExistente.Autor = model.Autor;
      libroExistente.AnioPublicacion = model.AnioPublicacion;
      libroExistente.EstaPrestado = model.EstaPrestado;


      await _context.SaveChangesAsync();

      return NoContent();
    }
    //Metodo auxiliar para verificar si un libro existe
    private bool LibroExists(int id)
    {
      return _context.Libros.Any(e => e.Id == id);
    }
  }
}
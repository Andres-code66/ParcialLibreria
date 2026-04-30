using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParcialLibreria.Data;
using ParcialLibreria.Models;

namespace ParcialLibreria.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LibrosController(AppDbContext context)
        {
            _context = context;
        }

        // PUNTO 2 - CRUD COMPLETO

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Libro>>> ObtenerTodos()
        {
            return await _context.Libros.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Libro>> ObtenerPorId(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro == null) return NotFound("Libro no encontrado");
            return libro;
        }

        [HttpPost]
        public async Task<ActionResult<Libro>> Crear(Libro libro)
        {
            if (libro.Tipo != "fisico" && libro.Tipo != "digital")
                return BadRequest("El tipo solo puede ser 'fisico' o 'digital'");

            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(ObtenerPorId), new { id = libro.Id }, libro);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, Libro libro)
        {
            if (id != libro.Id) return BadRequest("El ID no coincide");

            if (libro.Tipo != "fisico" && libro.Tipo != "digital")
                return BadRequest("El tipo solo puede ser 'fisico' o 'digital'");

            _context.Entry(libro).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro == null) return NotFound("Libro no encontrado");

            _context.Libros.Remove(libro);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // PUNTO 3 - Ordenar por nombre
        [HttpGet("ordenados")]
        public async Task<ActionResult<IEnumerable<Libro>>> ObtenerOrdenados()
        {
            return await _context.Libros.OrderBy(l => l.Nombre).ToListAsync();
        }

        // PUNTO 4 - Solo libros fisicos
        [HttpGet("fisicos")]
        public async Task<ActionResult<IEnumerable<Libro>>> ObtenerFisicos()
        {
            return await _context.Libros
                .Where(l => l.Tipo == "fisico")
                .ToListAsync();
        }

        // PUNTO 5 - Buscar por genero
        [HttpGet("genero/{genero}")]
        public async Task<ActionResult<IEnumerable<Libro>>> BuscarPorGenero(string genero)
        {
            var libros = await _context.Libros
                .Where(l => l.Genero.ToLower() == genero.ToLower())
                .ToListAsync();

            if (!libros.Any()) return NotFound("No hay libros de ese genero");
            return libros;
        }

        // PUNTO 6 - Solo el nombre del libro
        [HttpGet("nombres")]
        public async Task<ActionResult<IEnumerable<string>>> ObtenerNombres()
        {
            return await _context.Libros
                .Select(l => l.Nombre)
                .ToListAsync();
        }
    }
}

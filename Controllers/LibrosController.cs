using biblioteca.Data;
using biblioteca.DTOs;
using biblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.Controllers;

/// <summary>
/// Gestiona el catálogo de libros de la biblioteca.
/// </summary>
[ApiController]
[Route("api/libros")]
[Produces("application/json")]
public class LibrosController : ControllerBase
{
    private readonly BibliotecaContext _context;

    public LibrosController(BibliotecaContext context)
    {
        _context = context;
    }

    /// <summary>Obtiene la lista completa de libros.</summary>
    /// <response code="200">Lista de libros.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Libro>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Libro>>> GetLibros()
    {
        var libros = await _context.Libros.AsNoTracking().ToListAsync();
        return Ok(libros);
    }

    /// <summary>Obtiene un libro por su identificador.</summary>
    /// <param name="id">Identificador del libro.</param>
    /// <response code="200">Libro encontrado.</response>
    /// <response code="404">No existe un libro con ese identificador.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Libro), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Libro>> GetLibro(int id)
    {
        var libro = await _context.Libros.FindAsync(id);

        if (libro is null)
            return NotFound(new { mensaje = $"No se encontró el libro con Id {id}." });

        return Ok(libro);
    }

    /// <summary>Obtiene el catálogo de libros en forma paginada.</summary>
    /// <param name="pagina">Número de página (base 1). Por defecto 1.</param>
    /// <param name="tamanioPagina">Cantidad de elementos por página. Por defecto 10.</param>
    /// <response code="200">Página del catálogo.</response>
    /// <response code="400">Parámetros de paginación inválidos.</response>
    [HttpGet("paginado")]
    [ProducesResponseType(typeof(PagedResult<Libro>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<Libro>>> GetLibrosPaginado(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanioPagina = 10)
    {
        if (pagina < 1 || tamanioPagina < 1)
            return BadRequest(new { mensaje = "La página y el tamaño de página deben ser mayores que cero." });

        var totalRegistros = await _context.Libros.CountAsync();

        var datos = await _context.Libros
            .AsNoTracking()
            .OrderBy(l => l.Id)
            .Skip((pagina - 1) * tamanioPagina)
            .Take(tamanioPagina)
            .ToListAsync();

        var resultado = new PagedResult<Libro>
        {
            Pagina = pagina,
            TamanioPagina = tamanioPagina,
            TotalRegistros = totalRegistros,
            TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina),
            Datos = datos
        };

        return Ok(resultado);
    }

    /// <summary>Registra un nuevo libro.</summary>
    /// <param name="libro">Datos del libro a crear.</param>
    /// <response code="201">Libro creado correctamente.</response>
    /// <response code="400">Datos inválidos.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Libro), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Libro>> CrearLibro([FromBody] Libro libro)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        libro.Id = 0; // El identificador lo asigna la base de datos.
        _context.Libros.Add(libro);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetLibro), new { id = libro.Id }, libro);
    }

    /// <summary>Actualiza un libro existente.</summary>
    /// <param name="id">Identificador del libro a actualizar.</param>
    /// <param name="libro">Datos actualizados del libro.</param>
    /// <response code="204">Libro actualizado correctamente.</response>
    /// <response code="400">Datos inválidos.</response>
    /// <response code="404">No existe un libro con ese identificador.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActualizarLibro(int id, [FromBody] Libro libro)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existente = await _context.Libros.FindAsync(id);
        if (existente is null)
            return NotFound(new { mensaje = $"No se encontró el libro con Id {id}." });

        existente.Titulo = libro.Titulo;
        existente.Autor = libro.Autor;
        existente.AnioPublicacion = libro.AnioPublicacion;
        existente.Genero = libro.Genero;
        existente.NumeroPaginas = libro.NumeroPaginas;
        existente.Precio = libro.Precio;
        existente.Disponible = libro.Disponible;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Elimina un libro.</summary>
    /// <param name="id">Identificador del libro a eliminar.</param>
    /// <response code="204">Libro eliminado correctamente.</response>
    /// <response code="404">No existe un libro con ese identificador.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarLibro(int id)
    {
        var libro = await _context.Libros.FindAsync(id);
        if (libro is null)
            return NotFound(new { mensaje = $"No se encontró el libro con Id {id}." });

        _context.Libros.Remove(libro);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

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
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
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

    /// <summary>
    /// Obtiene el catálogo de libros con paginación, búsqueda parcial y ordenamiento.
    /// </summary>
    /// <param name="pagina">Número de página (base 1). Por defecto 1.</param>
    /// <param name="tamanoPagina">Cantidad de elementos por página. Por defecto 10.</param>
    /// <param name="buscar">Texto de búsqueda parcial sobre el título o el género.</param>
    /// <param name="ordenarPor">Campo de ordenamiento: id, titulo, aniopublicacion, genero, numeropaginas o precio.</param>
    /// <param name="direccion">Dirección del ordenamiento: asc o desc. Por defecto asc.</param>
    /// <response code="200">Página del catálogo.</response>
    /// <response code="400">Parámetros de consulta inválidos.</response>
    [HttpGet("paginado")]
    [ProducesResponseType(typeof(PagedResult<Libro>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<Libro>>> GetLibrosPaginado(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 10,
        [FromQuery] string? buscar = null,
        [FromQuery] string? ordenarPor = "id",
        [FromQuery] string? direccion = "asc")
    {
        if (pagina < 1 || tamanoPagina < 1)
            return BadRequest(new { mensaje = "La página y el tamaño de página deben ser mayores que cero." });

        var query = _context.Libros.AsNoTracking().AsQueryable();

        // Búsqueda parcial por título o género.
        if (!string.IsNullOrWhiteSpace(buscar))
            query = query.Where(l => l.Titulo.Contains(buscar) || l.Genero.Contains(buscar));

        // Ordenamiento dinámico.
        var descendente = string.Equals(direccion, "desc", StringComparison.OrdinalIgnoreCase);

        IQueryable<Libro>? ordenado = (ordenarPor?.ToLowerInvariant()) switch
        {
            "titulo" => descendente ? query.OrderByDescending(l => l.Titulo) : query.OrderBy(l => l.Titulo),
            "aniopublicacion" => descendente ? query.OrderByDescending(l => l.AnioPublicacion) : query.OrderBy(l => l.AnioPublicacion),
            "genero" => descendente ? query.OrderByDescending(l => l.Genero) : query.OrderBy(l => l.Genero),
            "numeropaginas" => descendente ? query.OrderByDescending(l => l.NumeroPaginas) : query.OrderBy(l => l.NumeroPaginas),
            "precio" => descendente ? query.OrderByDescending(l => l.Precio) : query.OrderBy(l => l.Precio),
            "id" or null or "" => descendente ? query.OrderByDescending(l => l.Id) : query.OrderBy(l => l.Id),
            _ => null
        };

        if (ordenado is null)
            return BadRequest(new { mensaje = "El campo de ordenamiento debe ser: id, titulo, aniopublicacion, genero, numeropaginas o precio." });

        var totalRegistros = await ordenado.CountAsync();

        var datos = await ordenado
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var resultado = new PagedResult<Libro>
        {
            Pagina = pagina,
            TamanoPagina = tamanoPagina,
            TotalRegistros = totalRegistros,
            TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanoPagina),
            Datos = datos
        };

        return Ok(resultado);
    }

    /// <summary>Registra un nuevo libro.</summary>
    /// <param name="libro">Datos del libro a crear.</param>
    /// <response code="201">Libro creado correctamente.</response>
    /// <response code="400">Datos inválidos o el autor indicado no existe.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Libro), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Libro>> CrearLibro([FromBody] Libro libro)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var autorExiste = await _context.Autores.AnyAsync(a => a.Id == libro.AutorId);
        if (!autorExiste)
            return BadRequest(new { mensaje = $"No existe un autor con Id {libro.AutorId}." });

        libro.Id = 0; // El identificador lo asigna la base de datos.
        _context.Libros.Add(libro);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetLibro), new { id = libro.Id }, libro);
    }

    /// <summary>Actualiza un libro existente.</summary>
    /// <param name="id">Identificador del libro a actualizar.</param>
    /// <param name="libro">Datos actualizados del libro.</param>
    /// <response code="204">Libro actualizado correctamente.</response>
    /// <response code="400">Datos inválidos o el autor indicado no existe.</response>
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

        var autorExiste = await _context.Autores.AnyAsync(a => a.Id == libro.AutorId);
        if (!autorExiste)
            return BadRequest(new { mensaje = $"No existe un autor con Id {libro.AutorId}." });

        existente.Titulo = libro.Titulo;
        existente.AnioPublicacion = libro.AnioPublicacion;
        existente.Genero = libro.Genero;
        existente.NumeroPaginas = libro.NumeroPaginas;
        existente.Precio = libro.Precio;
        existente.Disponible = libro.Disponible;
        existente.AutorId = libro.AutorId;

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

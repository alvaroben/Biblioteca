using biblioteca.Data;
using biblioteca.DTOs;
using biblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.Controllers;

/// <summary>
/// Gestiona el catálogo de autores de la biblioteca.
/// </summary>
[ApiController]
[Route("api/autores")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class AutoresController : ControllerBase
{
    private readonly BibliotecaContext _context;

    public AutoresController(BibliotecaContext context)
    {
        _context = context;
    }

    /// <summary>Obtiene la lista completa de autores.</summary>
    /// <response code="200">Lista de autores.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Autor>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Autor>>> GetAutores()
    {
        var autores = await _context.Autores.AsNoTracking().ToListAsync();
        return Ok(autores);
    }

    /// <summary>Obtiene un autor por su identificador.</summary>
    /// <param name="id">Identificador del autor.</param>
    /// <response code="200">Autor encontrado.</response>
    /// <response code="404">No existe un autor con ese identificador.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Autor), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Autor>> GetAutor(int id)
    {
        var autor = await _context.Autores.FindAsync(id);

        if (autor is null)
            return NotFound(new { mensaje = $"No se encontró el autor con Id {id}." });

        return Ok(autor);
    }

    /// <summary>Obtiene los libros pertenecientes a un autor específico.</summary>
    /// <param name="id">Identificador del autor.</param>
    /// <response code="200">Lista de libros del autor.</response>
    /// <response code="404">No existe un autor con ese identificador.</response>
    [HttpGet("{id:int}/libros")]
    [ProducesResponseType(typeof(IEnumerable<Libro>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<Libro>>> GetLibrosDelAutor(int id)
    {
        var autorExiste = await _context.Autores.AnyAsync(a => a.Id == id);
        if (!autorExiste)
            return NotFound(new { mensaje = $"No se encontró el autor con Id {id}." });

        var libros = await _context.Libros
            .AsNoTracking()
            .Where(l => l.AutorId == id)
            .ToListAsync();

        return Ok(libros);
    }

    /// <summary>
    /// Obtiene el catálogo de autores con paginación, búsqueda parcial y ordenamiento.
    /// </summary>
    /// <param name="pagina">Número de página (base 1). Por defecto 1.</param>
    /// <param name="tamanoPagina">Cantidad de elementos por página. Por defecto 10.</param>
    /// <param name="buscar">Texto de búsqueda parcial sobre el nombre o la nacionalidad.</param>
    /// <param name="ordenarPor">Campo de ordenamiento: id, nombre, nacionalidad o anionacimiento.</param>
    /// <param name="direccion">Dirección del ordenamiento: asc o desc. Por defecto asc.</param>
    /// <response code="200">Página del catálogo de autores.</response>
    /// <response code="400">Parámetros de consulta inválidos.</response>
    [HttpGet("paginado")]
    [ProducesResponseType(typeof(PagedResult<Autor>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<Autor>>> GetAutoresPaginado(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 10,
        [FromQuery] string? buscar = null,
        [FromQuery] string? ordenarPor = "id",
        [FromQuery] string? direccion = "asc")
    {
        if (pagina < 1 || tamanoPagina < 1)
            return BadRequest(new { mensaje = "La página y el tamaño de página deben ser mayores que cero." });

        var query = _context.Autores.AsNoTracking().AsQueryable();

        // Búsqueda parcial por nombre o nacionalidad.
        if (!string.IsNullOrWhiteSpace(buscar))
            query = query.Where(a => a.Nombre.Contains(buscar) || a.Nacionalidad.Contains(buscar));

        // Ordenamiento dinámico.
        var descendente = string.Equals(direccion, "desc", StringComparison.OrdinalIgnoreCase);

        IQueryable<Autor>? ordenado = (ordenarPor?.ToLowerInvariant()) switch
        {
            "nombre" => descendente ? query.OrderByDescending(a => a.Nombre) : query.OrderBy(a => a.Nombre),
            "nacionalidad" => descendente ? query.OrderByDescending(a => a.Nacionalidad) : query.OrderBy(a => a.Nacionalidad),
            "anionacimiento" => descendente ? query.OrderByDescending(a => a.AnioNacimiento) : query.OrderBy(a => a.AnioNacimiento),
            "id" or null or "" => descendente ? query.OrderByDescending(a => a.Id) : query.OrderBy(a => a.Id),
            _ => null
        };

        if (ordenado is null)
            return BadRequest(new { mensaje = "El campo de ordenamiento debe ser: id, nombre, nacionalidad o anionacimiento." });

        var totalRegistros = await ordenado.CountAsync();

        var datos = await ordenado
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var resultado = new PagedResult<Autor>
        {
            Pagina = pagina,
            TamanoPagina = tamanoPagina,
            TotalRegistros = totalRegistros,
            TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanoPagina),
            Datos = datos
        };

        return Ok(resultado);
    }

    /// <summary>Registra un nuevo autor.</summary>
    /// <param name="autor">Datos del autor a crear.</param>
    /// <response code="201">Autor creado correctamente.</response>
    /// <response code="400">Datos inválidos.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Autor), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Autor>> CrearAutor([FromBody] Autor autor)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        autor.Id = 0; // El identificador lo asigna la base de datos.
        _context.Autores.Add(autor);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAutor), new { id = autor.Id }, autor);
    }

    /// <summary>Actualiza un autor existente.</summary>
    /// <param name="id">Identificador del autor a actualizar.</param>
    /// <param name="autor">Datos actualizados del autor.</param>
    /// <response code="204">Autor actualizado correctamente.</response>
    /// <response code="400">Datos inválidos.</response>
    /// <response code="404">No existe un autor con ese identificador.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActualizarAutor(int id, [FromBody] Autor autor)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existente = await _context.Autores.FindAsync(id);
        if (existente is null)
            return NotFound(new { mensaje = $"No se encontró el autor con Id {id}." });

        existente.Nombre = autor.Nombre;
        existente.Nacionalidad = autor.Nacionalidad;
        existente.AnioNacimiento = autor.AnioNacimiento;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Elimina un autor.</summary>
    /// <param name="id">Identificador del autor a eliminar.</param>
    /// <response code="204">Autor eliminado correctamente.</response>
    /// <response code="404">No existe un autor con ese identificador.</response>
    /// <response code="409">El autor tiene libros asociados y no puede eliminarse.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EliminarAutor(int id)
    {
        var autor = await _context.Autores.FindAsync(id);
        if (autor is null)
            return NotFound(new { mensaje = $"No se encontró el autor con Id {id}." });

        var tieneLibros = await _context.Libros.AnyAsync(l => l.AutorId == id);
        if (tieneLibros)
            return Conflict(new { mensaje = $"No se puede eliminar el autor con Id {id} porque tiene libros asociados." });

        _context.Autores.Remove(autor);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

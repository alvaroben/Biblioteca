namespace biblioteca.DTOs;

/// <summary>
/// Resultado paginado genérico.
/// </summary>
/// <typeparam name="T">Tipo de los elementos de la página.</typeparam>
public class PagedResult<T>
{
    /// <summary>Número de página actual (base 1).</summary>
    public int Pagina { get; set; }

    /// <summary>Cantidad de elementos por página.</summary>
    public int TamanioPagina { get; set; }

    /// <summary>Total de registros disponibles.</summary>
    public int TotalRegistros { get; set; }

    /// <summary>Total de páginas calculadas.</summary>
    public int TotalPaginas { get; set; }

    /// <summary>Elementos de la página actual.</summary>
    public IEnumerable<T> Datos { get; set; } = Enumerable.Empty<T>();
}

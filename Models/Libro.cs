using System.ComponentModel.DataAnnotations;

namespace biblioteca.Models;

/// <summary>
/// Representa un libro del catálogo de la biblioteca.
/// </summary>
public class Libro
{
    /// <summary>Identificador único del libro.</summary>
    public int Id { get; set; }

    /// <summary>Título del libro.</summary>
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(200, ErrorMessage = "El título no puede superar los 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Autor del libro.</summary>
    [Required(ErrorMessage = "El autor es obligatorio.")]
    [StringLength(150, ErrorMessage = "El autor no puede superar los 150 caracteres.")]
    public string Autor { get; set; } = string.Empty;

    /// <summary>Año de publicación.</summary>
    [Range(1, 9999, ErrorMessage = "El año de publicación no es válido.")]
    public int AnioPublicacion { get; set; }

    /// <summary>Género literario.</summary>
    [StringLength(100, ErrorMessage = "El género no puede superar los 100 caracteres.")]
    public string Genero { get; set; } = string.Empty;

    /// <summary>Número de páginas.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "El número de páginas debe ser mayor que cero.")]
    public int NumeroPaginas { get; set; }

    /// <summary>Precio del libro.</summary>
    [Range(0, double.MaxValue, ErrorMessage = "El precio no puede ser negativo.")]
    public decimal Precio { get; set; }

    /// <summary>Indica si el libro está disponible.</summary>
    public bool Disponible { get; set; }
}

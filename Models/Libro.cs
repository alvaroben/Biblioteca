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
    [StringLength(200, MinimumLength = 1, ErrorMessage = "El título debe tener entre 1 y 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Año de publicación.</summary>
    [Range(1450, 2100, ErrorMessage = "El año de publicación debe estar entre 1450 y 2100.")]
    public int AnioPublicacion { get; set; }

    /// <summary>Género literario.</summary>
    [Required(ErrorMessage = "El género es obligatorio.")]
    [StringLength(50, ErrorMessage = "El género no puede superar los 50 caracteres.")]
    public string Genero { get; set; } = string.Empty;

    /// <summary>Número de páginas.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "El número de páginas debe ser mayor que cero.")]
    public int NumeroPaginas { get; set; }

    /// <summary>Precio del libro.</summary>
    [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser mayor o igual a cero.")]
    public decimal Precio { get; set; }

    /// <summary>Indica si el libro está disponible.</summary>
    public bool Disponible { get; set; }

    /// <summary>Identificador del autor del libro.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "El AutorId debe ser mayor que cero.")]
    public int AutorId { get; set; }
}

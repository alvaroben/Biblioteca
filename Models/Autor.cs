using System.ComponentModel.DataAnnotations;

namespace biblioteca.Models;

/// <summary>
/// Representa un autor del catálogo de la biblioteca.
/// </summary>
public class Autor
{
    /// <summary>Identificador único del autor.</summary>
    public int Id { get; set; }

    /// <summary>Nombre completo del autor.</summary>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Nacionalidad del autor.</summary>
    [Required(ErrorMessage = "La nacionalidad es obligatoria.")]
    [StringLength(50, ErrorMessage = "La nacionalidad no puede superar los 50 caracteres.")]
    public string Nacionalidad { get; set; } = string.Empty;

    /// <summary>Año de nacimiento del autor.</summary>
    [Range(1500, 2100, ErrorMessage = "El año de nacimiento debe estar entre 1500 y 2100.")]
    public int AnioNacimiento { get; set; }
}

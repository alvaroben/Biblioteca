using biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.Data;

/// <summary>
/// Contexto de Entity Framework Core para la base de datos de la biblioteca.
/// </summary>
public class BibliotecaContext : DbContext
{
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options)
        : base(options)
    {
    }

    /// <summary>Catálogo de libros.</summary>
    public DbSet<Libro> Libros => Set<Libro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Libro>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.Titulo).IsRequired().HasMaxLength(200);
            entity.Property(l => l.Autor).IsRequired().HasMaxLength(150);
            entity.Property(l => l.Genero).HasMaxLength(100);
            entity.Property(l => l.Precio).HasColumnType("decimal(18,2)");
        });

        base.OnModelCreating(modelBuilder);
    }
}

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

    /// <summary>Catálogo de autores.</summary>
    public DbSet<Autor> Autores => Set<Autor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Autor>(entity =>
        {
            entity.ToTable("Autores");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Nacionalidad).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Libro>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.Titulo).IsRequired().HasMaxLength(200);
            entity.Property(l => l.Genero).IsRequired().HasMaxLength(50);
            entity.Property(l => l.Precio).HasColumnType("decimal(18,2)");

            // Relación Libro -> Autor mediante la clave foránea AutorId.
            entity.HasOne<Autor>()
                .WithMany()
                .HasForeignKey(l => l.AutorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}

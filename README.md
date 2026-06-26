# API Biblioteca

API REST construida en **ASP.NET Core** para gestionar el catálogo de libros de una biblioteca. Permite consultar, registrar, actualizar y eliminar libros, además de obtener el catálogo de forma paginada. La información persiste en **SQL Server** mediante **Entity Framework Core**.

> Práctica — **Luis Fortuna**

## Tecnologías

- ASP.NET Core (net10.0)
- Entity Framework Core 10 (SQL Server)
- Swagger / OpenAPI (Swashbuckle)

## Entidad `Libro`

| Campo            | Tipo      | Descripción                       |
|------------------|-----------|-----------------------------------|
| `Id`             | `int`     | Identificador (autogenerado)      |
| `Titulo`         | `string`  | Título del libro                  |
| `Autor`          | `string`  | Autor                             |
| `AnioPublicacion`| `int`     | Año de publicación                |
| `Genero`         | `string`  | Género literario                  |
| `NumeroPaginas`  | `int`     | Número de páginas                 |
| `Precio`         | `decimal` | Precio                            |
| `Disponible`     | `bool`    | Disponibilidad                    |

## Endpoints (`/api/libros`)

| Método | Ruta                                                   | Descripción                       |
|--------|--------------------------------------------------------|-----------------------------------|
| GET    | `/api/libros`                                          | Lista todos los libros            |
| GET    | `/api/libros/{id}`                                     | Obtiene un libro por su Id        |
| GET    | `/api/libros/paginado?pagina=1&tamanioPagina=10`       | Catálogo paginado                 |
| POST   | `/api/libros`                                          | Registra un nuevo libro           |
| PUT    | `/api/libros/{id}`                                     | Actualiza un libro existente      |
| DELETE | `/api/libros/{id}`                                     | Elimina un libro                  |

## Configuración de la base de datos

1. Ejecutar el script [`Database/biblioteca.sql`](Database/biblioteca.sql) en SQL Server para crear la base de datos `BibliotecaDB`, la tabla `Libros` y datos de ejemplo.
2. Ajustar la cadena de conexión `DefaultConnection` en [`appsettings.json`](appsettings.json) según tu servidor:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=BibliotecaDB;User Id=sa;Password=Your_password123;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

### Alternativa con migraciones de EF Core

En lugar del script SQL, también se puede generar la base de datos con EF Core:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Ejecución

```bash
dotnet run
```

La documentación interactiva de **Swagger** queda disponible en:

```
http://localhost:5158/swagger
```

## Ejemplo de cuerpo para POST / PUT

```json
{
  "titulo": "Cien años de soledad",
  "autor": "Gabriel García Márquez",
  "anioPublicacion": 1967,
  "genero": "Realismo mágico",
  "numeroPaginas": 471,
  "precio": 19.99,
  "disponible": true
}
```

## Capturas

> Por cada endpoint, agregar aquí las capturas de **Postman** y del **resultado** obtenido.

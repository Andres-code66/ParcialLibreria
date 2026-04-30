# Parcial Programacion Web - Libreria API

## IMPORTANTE: Cambia tu nombre en Program.cs
Busca esta linea y pon tu nombre:
  Title = "Parcial Libreria - TU NOMBRE AQUI",

## Pasos para correr el proyecto

1. Abre la carpeta en VSCode
2. Abre la terminal: Ctrl + ñ
3. Ejecuta los siguientes comandos:

   dotnet restore
   dotnet run

4. Abre el navegador en: http://localhost:5000/swagger

## Extensiones necesarias en VSCode
- C# Dev Kit (Microsoft)
- C# (Microsoft)

## Endpoints del parcial

| Punto | Metodo | URL                         | Descripcion                    |
|-------|--------|-----------------------------|--------------------------------|
| 2     | GET    | /api/libros                 | Todos los libros               |
| 2     | GET    | /api/libros/{id}            | Libro por ID                   |
| 2     | POST   | /api/libros                 | Crear libro                    |
| 2     | PUT    | /api/libros/{id}            | Actualizar libro               |
| 2     | DELETE | /api/libros/{id}            | Eliminar libro                 |
| 3     | GET    | /api/libros/ordenados       | Libros ordenados por nombre    |
| 4     | GET    | /api/libros/fisicos         | Solo libros fisicos            |
| 5     | GET    | /api/libros/genero/{genero} | Buscar por genero              |
| 6     | GET    | /api/libros/nombres         | Solo los nombres de los libros |

## Notas
- Libreria NO tiene CRUD (es tabla de parametros)
- Tipo de libro: solo acepta "fisico" o "digital"

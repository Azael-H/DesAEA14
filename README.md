# DesAEA14 - Laboratorio 14 (Code First)

API REST en ASP.NET Core (.NET 8) con Entity Framework Core Code First y SQL Server.
Modelo: Course, Grade, Student, Enrollment (según el diagrama del laboratorio).

## Ejecutar
```bash
cd Api
dotnet tool install --global dotnet-ef      # una sola vez
dotnet ef migrations add InitialCreate      # genera la migración Code First
dotnet ef database update                   # crea la base de datos
dotnet run                                  # Swagger en http://localhost:5014/swagger
```
Ajusta `ConnectionStrings:DefaultConnection` en `Api/appsettings.json` si no usas LocalDB.

## Endpoints
| # | Operación | Endpoint |
|---|-----------|----------|
| 1 | Insertar Curso | POST /api/courses/insert |
| 2 | Eliminar Curso | DELETE /api/courses/delete |
| 3 | Insertar Grado | POST /api/grades/insert |
| 4 | Eliminar Grado | DELETE /api/grades/delete |
| 5 | Insertar Estudiante | POST /api/students/insert |
| 6 | Actualizar Datos Contacto | PUT /api/students/update-contact |
| 7 | Actualizar Datos Personales | PUT /api/students/update-personal |
| 8 | Insertar Lista de Estudiantes por grado | POST /api/students/insert-list |
| 9 | Eliminar Lista de Cursos | DELETE /api/courses/delete-list |
| 10 | Matricular | POST /api/enrollments/enroll |

Los Request están en `Api/Requests/Requests.cs`.

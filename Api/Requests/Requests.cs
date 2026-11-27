using System.ComponentModel.DataAnnotations;

namespace DesAEA14.Api.Requests;

// 1. Insertar Curso
public class InsertCourseRequest
{
    [Required, MaxLength(45)] public string Name { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int Credit { get; set; }
}

// 2. Eliminar Curso
public class DeleteCourseRequest
{
    public int Id { get; set; }
}

// 3. Insertar Grado
public class InsertGradeRequest
{
    [Required, MaxLength(45)] public string Name { get; set; } = string.Empty;
    [Required, MaxLength(45)] public string Description { get; set; } = string.Empty;
}

// 4. Eliminar Grado
public class DeleteGradeRequest
{
    public int Id { get; set; }
}

// 5. Insertar Estudiante
public class InsertStudentRequest
{
    public int Grade { get; set; }
    [Required, MaxLength(45)] public string FirstName { get; set; } = string.Empty;
    [Required, MaxLength(45)] public string LastName { get; set; } = string.Empty;
    [MaxLength(45)] public string Phone { get; set; } = string.Empty;
    [MaxLength(45), EmailAddress] public string Email { get; set; } = string.Empty;
}

// 6. Actualizar Datos Contacto
public class UpdateContactRequest
{
    public int Id { get; set; }
    [MaxLength(45)] public string Phone { get; set; } = string.Empty;
    [MaxLength(45), EmailAddress] public string Email { get; set; } = string.Empty;
}

// 7. Actualizar Datos Personales
public class UpdatePersonalRequest
{
    public int Id { get; set; }
    [Required, MaxLength(45)] public string FirstName { get; set; } = string.Empty;
    [Required, MaxLength(45)] public string LastName { get; set; } = string.Empty;
}

// Item de estudiante (sin grado: el grado viene en IdGrade)
public class StudentItem
{
    [Required, MaxLength(45)] public string FirstName { get; set; } = string.Empty;
    [Required, MaxLength(45)] public string LastName { get; set; } = string.Empty;
    [MaxLength(45)] public string Phone { get; set; } = string.Empty;
    [MaxLength(45), EmailAddress] public string Email { get; set; } = string.Empty;
}

// 8. Insertar Lista de Estudiantes por grado
public class InsertStudentListRequest
{
    public int IdGrade { get; set; }
    [Required, MinLength(1)] public List<StudentItem> Students { get; set; } = new();
}

// Item de curso (solo identificador)
public class CourseItem
{
    public int Id { get; set; }
}

// 9. Eliminar Lista de Cursos
public class DeleteCourseListRequest
{
    [Required, MinLength(1)] public List<CourseItem> Courses { get; set; } = new();
}

// 10. Matricular
public class EnrollRequest
{
    public int IdStudent { get; set; }
    [Required, MinLength(1)] public List<CourseItem> Courses { get; set; } = new();
}

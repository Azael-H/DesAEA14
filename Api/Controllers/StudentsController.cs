using DesAEA14.Api.Data;
using DesAEA14.Api.Entities;
using DesAEA14.Api.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesAEA14.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public StudentsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Students.AsNoTracking().ToListAsync());

    // 5. Insertar Estudiante
    [HttpPost("insert")]
    public async Task<IActionResult> Insert(InsertStudentRequest request)
    {
        if (!await _db.Grades.AnyAsync(g => g.Id == request.Grade))
            return NotFound($"Grado {request.Grade} no existe.");

        var student = new Student
        {
            GradeId = request.Grade,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Phone = request.Phone,
            Email = request.Email
        };
        _db.Students.Add(student);
        await _db.SaveChangesAsync();
        return Ok(student);
    }

    // 6. Actualizar Datos Contacto
    [HttpPut("update-contact")]
    public async Task<IActionResult> UpdateContact(UpdateContactRequest request)
    {
        var student = await _db.Students.FindAsync(request.Id);
        if (student is null) return NotFound($"Estudiante {request.Id} no existe.");

        student.Phone = request.Phone;
        student.Email = request.Email;
        await _db.SaveChangesAsync();
        return Ok(student);
    }

    // 7. Actualizar Datos Personales
    [HttpPut("update-personal")]
    public async Task<IActionResult> UpdatePersonal(UpdatePersonalRequest request)
    {
        var student = await _db.Students.FindAsync(request.Id);
        if (student is null) return NotFound($"Estudiante {request.Id} no existe.");

        student.FirstName = request.FirstName;
        student.LastName = request.LastName;
        await _db.SaveChangesAsync();
        return Ok(student);
    }

    // 8. Insertar Lista de Estudiantes por grado
    [HttpPost("insert-list")]
    public async Task<IActionResult> InsertList(InsertStudentListRequest request)
    {
        if (!await _db.Grades.AnyAsync(g => g.Id == request.IdGrade))
            return NotFound($"Grado {request.IdGrade} no existe.");

        var students = request.Students.Select(s => new Student
        {
            GradeId = request.IdGrade,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Phone = s.Phone,
            Email = s.Email
        }).ToList();

        _db.Students.AddRange(students);
        await _db.SaveChangesAsync();
        return Ok(students);
    }
}

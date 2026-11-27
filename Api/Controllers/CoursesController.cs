using DesAEA14.Api.Data;
using DesAEA14.Api.Entities;
using DesAEA14.Api.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesAEA14.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _db;
    public CoursesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Courses.AsNoTracking().ToListAsync());

    // 1. Insertar Curso
    [HttpPost("insert")]
    public async Task<IActionResult> Insert(InsertCourseRequest request)
    {
        var course = new Course { Name = request.Name, Credit = request.Credit };
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();
        return Ok(course);
    }

    // 2. Eliminar Curso
    [HttpDelete("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteCourseRequest request)
    {
        var course = await _db.Courses.FindAsync(request.Id);
        if (course is null) return NotFound($"Curso {request.Id} no existe.");
        if (await _db.Enrollments.AnyAsync(e => e.CourseId == request.Id))
            return Conflict("El curso tiene matrículas y no se puede eliminar.");

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // 9. Eliminar Lista de Cursos
    [HttpDelete("delete-list")]
    public async Task<IActionResult> DeleteList([FromBody] DeleteCourseListRequest request)
    {
        var ids = request.Courses.Select(c => c.Id).Distinct().ToList();
        var courses = await _db.Courses.Where(c => ids.Contains(c.Id)).ToListAsync();

        var missing = ids.Except(courses.Select(c => c.Id)).ToList();
        if (missing.Count > 0)
            return NotFound($"Cursos inexistentes: {string.Join(", ", missing)}.");

        var enrolled = await _db.Enrollments
            .Where(e => ids.Contains(e.CourseId))
            .Select(e => e.CourseId).Distinct().ToListAsync();
        if (enrolled.Count > 0)
            return Conflict($"Cursos con matrículas: {string.Join(", ", enrolled)}.");

        _db.Courses.RemoveRange(courses);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

using DesAEA14.Api.Data;
using DesAEA14.Api.Entities;
using DesAEA14.Api.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesAEA14.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public EnrollmentsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Enrollments.AsNoTracking().ToListAsync());

    // 10. Matricular
    [HttpPost("enroll")]
    public async Task<IActionResult> Enroll(EnrollRequest request)
    {
        if (!await _db.Students.AnyAsync(s => s.Id == request.IdStudent))
            return NotFound($"Estudiante {request.IdStudent} no existe.");

        var courseIds = request.Courses.Select(c => c.Id).Distinct().ToList();
        var existing = await _db.Courses.Where(c => courseIds.Contains(c.Id)).Select(c => c.Id).ToListAsync();
        var missing = courseIds.Except(existing).ToList();
        if (missing.Count > 0)
            return NotFound($"Cursos inexistentes: {string.Join(", ", missing)}.");

        var alreadyEnrolled = await _db.Enrollments
            .Where(e => e.StudentId == request.IdStudent && courseIds.Contains(e.CourseId))
            .Select(e => e.CourseId).ToListAsync();
        if (alreadyEnrolled.Count > 0)
            return Conflict($"El estudiante ya está matriculado en: {string.Join(", ", alreadyEnrolled)}.");

        var now = DateTime.Now;
        var enrollments = courseIds.Select(id => new Enrollment
        {
            StudentId = request.IdStudent,
            CourseId = id,
            Date = now
        }).ToList();

        _db.Enrollments.AddRange(enrollments);
        await _db.SaveChangesAsync();
        return Ok(enrollments);
    }
}

using DesAEA14.Api.Data;
using DesAEA14.Api.Entities;
using DesAEA14.Api.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesAEA14.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradesController : ControllerBase
{
    private readonly AppDbContext _db;
    public GradesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Grades.AsNoTracking().ToListAsync());

    // 3. Insertar Grado
    [HttpPost("insert")]
    public async Task<IActionResult> Insert(InsertGradeRequest request)
    {
        var grade = new Grade { Name = request.Name, Description = request.Description };
        _db.Grades.Add(grade);
        await _db.SaveChangesAsync();
        return Ok(grade);
    }

    // 4. Eliminar Grado
    [HttpDelete("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteGradeRequest request)
    {
        var grade = await _db.Grades.FindAsync(request.Id);
        if (grade is null) return NotFound($"Grado {request.Id} no existe.");

        _db.Grades.Remove(grade);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

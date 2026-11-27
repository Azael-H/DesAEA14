using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DesAEA14.Api.Entities;

[Table("Course")]
public class Course
{
    [Key, Column("idCourse")]
    public int Id { get; set; }

    [MaxLength(45)]
    public string Name { get; set; } = string.Empty;

    public int Credit { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

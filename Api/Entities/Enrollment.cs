using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DesAEA14.Api.Entities;

[Table("Enrollment")]
public class Enrollment
{
    [Key, Column("idEnrollment")]
    public int Id { get; set; }

    [Column("Student_idStudent")]
    public int StudentId { get; set; }

    [ForeignKey(nameof(StudentId))]
    public Student? Student { get; set; }

    [Column("Course_idCourse")]
    public int CourseId { get; set; }

    [ForeignKey(nameof(CourseId))]
    public Course? Course { get; set; }

    public DateTime Date { get; set; }
}

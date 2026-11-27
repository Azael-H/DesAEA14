using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DesAEA14.Api.Entities;

[Table("Student")]
public class Student
{
    [Key, Column("idStudent")]
    public int Id { get; set; }

    [Column("Grade_idGrade")]
    public int GradeId { get; set; }

    [ForeignKey(nameof(GradeId))]
    public Grade? Grade { get; set; }

    [MaxLength(45)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(45)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(45)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(45)]
    public string Email { get; set; } = string.Empty;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DesAEA14.Api.Entities;

[Table("Grade")]
public class Grade
{
    [Key, Column("idGrade")]
    public int Id { get; set; }

    [MaxLength(45)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(45)]
    public string Description { get; set; } = string.Empty;

    public ICollection<Student> Students { get; set; } = new List<Student>();
}

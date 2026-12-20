using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CertVerify.DAL.Model;

[Table("students")]
public class Student
{
    [Key]
    public Guid id { get; set; }

    [Required, MaxLength(160)]
    public string name { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    public string roll_number { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string registration_number { get; set; } = string.Empty;

    [Required, MaxLength(160)]
    public string institute { get; set; } = string.Empty;

    [Range(1900, 2200)]
    public int passing_year { get; set; }

    [Required, MaxLength(40)]
    public string result { get; set; } = string.Empty;

    public DateTime created_at { get; set; } = DateTime.UtcNow;

    public Certificate? certificate { get; set; }
}

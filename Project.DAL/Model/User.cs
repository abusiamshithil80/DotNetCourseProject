using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CertVerify.DAL.Model;

[Table("users")]
public class User
{
    [Key]
    public Guid id { get; set; }

    [Required, MaxLength(120)]
    public string name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(256)]
    public string email { get; set; } = string.Empty;

    [Required]
    public string password { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string role { get; set; } = "Staff";
}

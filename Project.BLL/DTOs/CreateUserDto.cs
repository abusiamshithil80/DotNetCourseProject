using System.ComponentModel.DataAnnotations;

namespace CertVerify.BLL.DTOs;

public class CreateUserDto
{
    [Required, MaxLength(120)]
    public string name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(256)]
    public string email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string password { get; set; } = string.Empty;

    [Required, RegularExpression("^(Admin|Staff)$", ErrorMessage = "Role must be Admin or Staff.")]
    public string role { get; set; } = "Staff";
}

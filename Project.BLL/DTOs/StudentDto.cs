namespace CertVerify.BLL.DTOs;

public class StudentDto
{
    public Guid id { get; set; }
    public string name { get; set; } = string.Empty;
    public string roll_number { get; set; } = string.Empty;
    public string registration_number { get; set; } = string.Empty;
    public string institute { get; set; } = string.Empty;
    public int passing_year { get; set; }
    public string result { get; set; } = string.Empty;
    public DateTime created_at { get; set; }
    public string? certificate_number { get; set; }
    public bool is_revoked { get; set; }
}

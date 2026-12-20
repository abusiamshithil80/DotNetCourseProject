using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CertVerify.DAL.Model;

// Shared integration model for Member 1's certificate issuance and verification feature.
[Table("certificates")]
public class Certificate
{
    [Key]
    public Guid id { get; set; }

    [Required, MaxLength(40)]
    public string certificate_number { get; set; } = string.Empty;

    [Required, MaxLength(64)]
    public string signature { get; set; } = string.Empty;

    public bool is_revoked { get; set; }

    [MaxLength(500)]
    public string? revoke_reason { get; set; }

    public DateTime? revoked_at { get; set; }

    public DateTime issued_at { get; set; } = DateTime.UtcNow;

    public Guid StudentId { get; set; }

    [ForeignKey(nameof(StudentId))]
    public Student student { get; set; } = null!;
}

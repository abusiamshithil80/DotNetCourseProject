using Microsoft.EntityFrameworkCore;
using CertVerify.DAL.Model;
using System.Security.Cryptography;
using System.Text;

namespace CertVerify.DAL.EF;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Certificate> Certificates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().HasIndex(user => user.email).IsUnique();
        modelBuilder.Entity<Student>().HasIndex(student => student.registration_number).IsUnique();
        modelBuilder.Entity<Student>()
            .HasOne(student => student.certificate)
            .WithOne(certificate => certificate.student)
            .HasForeignKey<Certificate>(certificate => certificate.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>().HasData(new User
        {
            id = Guid.Parse("8f25d3d7-06b0-4d4b-b862-c49ab8b5f369"),
            name = "CertVerify Admin",
            email = "admin@certverify.com",
            password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("Admin123"))),
            role = "Admin"
        });
    }
}

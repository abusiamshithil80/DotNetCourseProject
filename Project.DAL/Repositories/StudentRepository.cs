using Microsoft.EntityFrameworkCore;
using CertVerify.DAL.EF;
using CertVerify.DAL.Model;

namespace CertVerify.DAL.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Student>> GetStudents() =>
        await _context.Students.AsNoTracking().Include(student => student.certificate)
            .OrderBy(student => student.name).ToListAsync();

    public async Task<IEnumerable<Student>> SearchStudents(string query)
    {
        var term = query.Trim();
        return await _context.Students.AsNoTracking().Include(student => student.certificate)
            .Where(student => student.name.Contains(term) || student.roll_number.Contains(term) ||
                              student.registration_number.Contains(term) || student.institute.Contains(term))
            .OrderBy(student => student.name).ToListAsync();
    }

    public Task<Student?> GetById(Guid id) =>
        _context.Students.Include(student => student.certificate)
            .FirstOrDefaultAsync(student => student.id == id);

    public Task<Student?> GetByRegistrationNumber(string registrationNumber) =>
        _context.Students.AsNoTracking().Include(student => student.certificate)
            .FirstOrDefaultAsync(student => student.registration_number == registrationNumber);

    public async Task CreateStudent(Student student)
    {
        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateStudent(Student student)
    {
        _context.Students.Update(student);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteStudent(Guid id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null) return false;
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<int> CountStudents() => _context.Students.CountAsync();
}

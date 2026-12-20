using CertVerify.DAL.Model;

namespace CertVerify.DAL.Repositories;

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetStudents();
    Task<IEnumerable<Student>> SearchStudents(string query);
    Task<Student?> GetById(Guid id);
    Task<Student?> GetByRegistrationNumber(string registrationNumber);
    Task CreateStudent(Student student);
    Task UpdateStudent(Student student);
    Task<bool> DeleteStudent(Guid id);
    Task<int> CountStudents();
}

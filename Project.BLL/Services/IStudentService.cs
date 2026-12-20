using CertVerify.BLL.DTOs;

namespace CertVerify.BLL.Services;

public interface IStudentService
{
    Task<IEnumerable<StudentDto>> GetStudents();
    Task<IEnumerable<StudentDto>> SearchStudents(string query);
    Task<StudentDto?> GetStudentById(Guid id);
    Task<StudentDto?> GetStudentByRegistrationNumber(string registrationNumber);
    Task<StudentDto?> CreateStudent(CreateStudentDto studentDto);
    Task<StudentDto?> UpdateStudent(Guid id, UpdateStudentDto studentDto);
    Task<bool> DeleteStudent(Guid id);
}

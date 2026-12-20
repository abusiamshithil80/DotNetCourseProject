using AutoMapper;
using CertVerify.BLL.DTOs;
using CertVerify.BLL.Helpers;
using CertVerify.DAL.Model;
using CertVerify.DAL.Repositories;

namespace CertVerify.BLL.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;
    private readonly IMapper _mapper;
    private readonly string _hmacSecret;

    public StudentService(IStudentRepository repo, IMapper mapper, string hmacSecret)
    {
        _repo = repo;
        _mapper = mapper;
        _hmacSecret = hmacSecret;
    }

    public async Task<IEnumerable<StudentDto>> GetStudents() =>
        _mapper.Map<IEnumerable<StudentDto>>(await _repo.GetStudents());

    public async Task<IEnumerable<StudentDto>> SearchStudents(string query) =>
        _mapper.Map<IEnumerable<StudentDto>>(await _repo.SearchStudents(query));

    public async Task<StudentDto?> GetStudentById(Guid id)
    {
        var student = await _repo.GetById(id);
        return student is null ? null : _mapper.Map<StudentDto>(student);
    }

    public async Task<StudentDto?> GetStudentByRegistrationNumber(string registrationNumber)
    {
        var student = await _repo.GetByRegistrationNumber(registrationNumber);
        return student is null ? null : _mapper.Map<StudentDto>(student);
    }

    public async Task<StudentDto?> CreateStudent(CreateStudentDto studentDto)
    {
        var registrationNumber = studentDto.registration_number.Trim();
        if (await _repo.GetByRegistrationNumber(registrationNumber) is not null) return null;

        var student = _mapper.Map<Student>(studentDto);
        student.id = Guid.NewGuid();
        student.name = studentDto.name.Trim();
        student.roll_number = studentDto.roll_number.Trim();
        student.registration_number = registrationNumber;
        student.institute = studentDto.institute.Trim();
        student.result = studentDto.result.Trim();
        student.created_at = DateTime.UtcNow;
        await _repo.CreateStudent(student);
        return _mapper.Map<StudentDto>(student);
    }

    public async Task<StudentDto?> UpdateStudent(Guid id, UpdateStudentDto studentDto)
    {
        var student = await _repo.GetById(id);
        if (student is null) return null;

        var duplicate = await _repo.GetByRegistrationNumber(studentDto.registration_number.Trim());
        if (duplicate is not null && duplicate.id != id) return null;

        _mapper.Map(studentDto, student);
        student.name = studentDto.name.Trim();
        student.roll_number = studentDto.roll_number.Trim();
        student.registration_number = studentDto.registration_number.Trim();
        student.institute = studentDto.institute.Trim();
        student.result = studentDto.result.Trim();

        if (student.certificate is not null)
            student.certificate.signature = SignatureHelper.CreateSignature(student, _hmacSecret);

        await _repo.UpdateStudent(student);
        return _mapper.Map<StudentDto>(student);
    }

    public Task<bool> DeleteStudent(Guid id) => _repo.DeleteStudent(id);
}

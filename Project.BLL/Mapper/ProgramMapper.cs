using AutoMapper;
using CertVerify.BLL.DTOs;
using CertVerify.DAL.Model;

namespace CertVerify.BLL.Mapper;

public class ProgramMapper : Profile
{
    public ProgramMapper()
    {
        CreateMap<User, UserDto>();
        CreateMap<CreateUserDto, User>();
        CreateMap<Student, StudentDto>()
            .ForMember(destination => destination.certificate_number,
                options => options.MapFrom(source => source.certificate == null ? null : source.certificate.certificate_number))
            .ForMember(destination => destination.is_revoked,
                options => options.MapFrom(source => source.certificate != null && source.certificate.is_revoked));
        CreateMap<CreateStudentDto, Student>();
        CreateMap<UpdateStudentDto, Student>();
    }
}

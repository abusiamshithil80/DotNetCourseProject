using CertVerify.BLL.DTOs;

namespace CertVerify.BLL.Services;

public interface IUserService
{
    Task<UserDto?> Login(LoginDto loginDto);
    Task<IEnumerable<UserDto>> GetUsers();
    Task<UserDto?> GetUserById(Guid id);
    Task<UserDto?> CreateUser(CreateUserDto userDto);
    Task<bool> DeleteUser(Guid id);
}

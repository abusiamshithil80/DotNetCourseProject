using AutoMapper;
using CertVerify.BLL.DTOs;
using CertVerify.BLL.Helpers;
using CertVerify.DAL.Model;
using CertVerify.DAL.Repositories;

namespace CertVerify.BLL.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;
    private readonly IMapper _mapper;

    public UserService(IUserRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<UserDto?> Login(LoginDto loginDto)
    {
        var user = await _repo.GetByEmail(loginDto.email);
        if (user is null || !PasswordHelper.Verify(loginDto.password, user.password)) return null;
        return _mapper.Map<UserDto>(user);
    }

    public async Task<IEnumerable<UserDto>> GetUsers() =>
        _mapper.Map<IEnumerable<UserDto>>(await _repo.GetUsers());

    public async Task<UserDto?> GetUserById(Guid id)
    {
        var user = await _repo.GetById(id);
        return user is null ? null : _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto?> CreateUser(CreateUserDto userDto)
    {
        var email = userDto.email.Trim();
        if (await _repo.GetByEmail(email) is not null) return null;

        var user = _mapper.Map<User>(userDto);
        user.id = Guid.NewGuid();
        user.name = userDto.name.Trim();
        user.email = email;
        user.role = userDto.role.Trim();
        user.password = PasswordHelper.Hash(userDto.password);
        await _repo.CreateUser(user);
        return _mapper.Map<UserDto>(user);
    }

    public Task<bool> DeleteUser(Guid id) => _repo.DeleteUser(id);
}

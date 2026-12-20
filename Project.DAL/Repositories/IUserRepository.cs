using CertVerify.DAL.Model;

namespace CertVerify.DAL.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetUsers();
    Task<User?> GetById(Guid id);
    Task<User?> GetByEmail(string email);
    Task CreateUser(User user);
    Task<bool> DeleteUser(Guid id);
    Task<int> CountUsers();
}

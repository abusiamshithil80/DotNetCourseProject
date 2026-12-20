using Microsoft.EntityFrameworkCore;
using CertVerify.DAL.EF;
using CertVerify.DAL.Model;

namespace CertVerify.DAL.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<User>> GetUsers() =>
        await _context.Users.AsNoTracking().OrderBy(user => user.name).ToListAsync();

    public Task<User?> GetById(Guid id) =>
        _context.Users.FirstOrDefaultAsync(user => user.id == id);

    public Task<User?> GetByEmail(string email)
    {
        var normalizedEmail = email.Trim().ToUpperInvariant();
        return _context.Users.FirstOrDefaultAsync(user => user.email.ToUpper() == normalizedEmail);
    }

    public async Task CreateUser(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteUser(Guid id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null) return false;
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<int> CountUsers() => _context.Users.CountAsync();
}

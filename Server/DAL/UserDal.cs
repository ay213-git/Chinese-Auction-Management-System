using EF_core.DAL;
using EF_core.Models;
using Microsoft.EntityFrameworkCore;

public class UserDal : IUserDal
{
    private readonly ChineseSaleContext _context;

    public UserDal(ChineseSaleContext context)
    {
        _context = context;
    }

    public async Task<List<User>> GetAll() =>
        await _context.Users.ToListAsync();

    public async Task<User?> GetById(int id) =>
        await _context.Users.FindAsync(id);

    public async Task<User?> GetByEmail(string email) =>
        await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task Add(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task<User?> Update(User user)
    {
        var existingUser = await _context.Users.FindAsync(user.Id);
        if (existingUser == null)
            return null;

        existingUser.UserName = user.UserName;
        existingUser.Email = user.Email;
        existingUser.Phone = user.Phone;

        if (!string.IsNullOrEmpty(user.PasswordHash))
        {
            existingUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
        }

        await _context.SaveChangesAsync();
        return existingUser;
    }

    public async Task Delete(int id)
    {
        var user = await GetById(id);
        if (user == null) return;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }
}

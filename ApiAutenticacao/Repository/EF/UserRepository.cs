using ApiAutenticacao.Context;
using ApiAutenticacao.Interfaces;
using ApiAutenticacao.Models;
using Microsoft.EntityFrameworkCore;


namespace ApiAutenticacao.Repository.EF;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;
    public UserRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> GetEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }
}



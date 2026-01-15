using ApiAutenticacao.DTOs;
using ApiAutenticacao.Models;

namespace ApiAutenticacao.Interfaces;

public interface IUserRepository
{
    Task<User> CreateAsync(User user);
    Task<User> GetEmailAsync(string email);
}

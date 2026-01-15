using ApiAutenticacao.DTOs;
using ApiAutenticacao.Interfaces;
using ApiAutenticacao.Models;
using AutoMapper;
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;



namespace ApiAutenticacao.Services;

public class AuthServices : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;

    public AuthServices(IUserRepository userRepository, IMapper mapper, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _configuration = configuration;
    }

    public async Task<UserLoginResponseDto> RegisterAsync(UserRegisterDto userRegister)
    {
        var userExists = await _userRepository.GetEmailAsync(userRegister.Email);

        if(userExists != null)
        {
            throw new InvalidOperationException("Email já cadastrado.");
        }

        var user = _mapper.Map<User>(userRegister);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(userRegister.Password);

        await _userRepository.CreateAsync(user);

        var token = GenerateJwtToken(user);

        var response = _mapper.Map<UserLoginResponseDto>(user);
        response.Token = token;
        return response;


    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"]));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
         {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Name, user.Nome),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(8),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

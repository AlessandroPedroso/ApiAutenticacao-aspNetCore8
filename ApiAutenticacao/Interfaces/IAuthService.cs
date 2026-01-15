using ApiAutenticacao.DTOs;

namespace ApiAutenticacao.Interfaces;

public interface IAuthService
{
    Task<UserLoginResponseDto> RegisterAsync(UserRegisterDto userRegister);
}

using ApiAutenticacao.DTOs;
using ApiAutenticacao.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiAutenticacao.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController:ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost]
    public async Task<ActionResult<UserLoginResponseDto>> CadastrarUser(UserRegisterDto userRegisterDto)
    {
        try
        {
            var result = await _authService.RegisterAsync(userRegisterDto);

            return Ok(result);
        }
        catch(InvalidOperationException ex)
        {
            return BadRequest(new {message = ex.Message});
        }
    }
}

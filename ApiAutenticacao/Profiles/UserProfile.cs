using ApiAutenticacao.DTOs;
using ApiAutenticacao.Models;
using AutoMapper;

namespace ApiAutenticacao.Profiles;

public class UserProfile:Profile
{
    public UserProfile()
    {
        CreateMap<UserRegisterDto, User>().ForMember(dest=> dest.CreatedAt, opt=> opt.MapFrom(src=> DateTime.UtcNow));
        CreateMap<User, UserLoginResponseDto>().ForMember(dest=> dest.Token, opt=> opt.Ignore());
    }
}

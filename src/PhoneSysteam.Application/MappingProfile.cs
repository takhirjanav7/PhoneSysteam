using AutoMapper;
using PhoneSysteam.Application.DTOs.PhoneDtos;
using PhoneSysteam.Application.DTOs.SignInDtos;
using PhoneSysteam.Application.DTOs.UserDtos;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Application;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Register Mapping
        CreateMap<RegisterDto, User>();

        // Login responsega userdan mapping
        CreateMap<User, UserTokenDto>();

        CreateMap<UpdateUserDto, User>();
        CreateMap<CreateUserDto, User>();
        CreateMap<User, UserDto>();


        CreateMap<User, LoginResponseDto>();

        // Phone Mappings
        CreateMap<PhoneCreateDto, Phone>();
        CreateMap<PhoneUpdateDto, Phone>();
        CreateMap<Phone, PhoneResponseDto>();
    }
}
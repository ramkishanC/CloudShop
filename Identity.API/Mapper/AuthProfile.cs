using AutoMapper;
using Identity.API.DTOs;
using Identity.API.Entities;

namespace Identity.API.Mapper
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<RegisterRequestDto, User>();
            CreateMap<User, UserResponseDto>()
                .ForMember(d => d.FullName, o => o.MapFrom(s => $"{s.FirstName} {s.LastName}"));
            CreateMap<User, UserAdminDto>();
            CreateMap<User, UserProfileDto>().ReverseMap();

        }
    }
}

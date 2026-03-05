using AutoMapper;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Automapper;

public class UserProfile : Profile
{
    public UserProfile()
    {
        // Role
        CreateMap<Role, RoleResponseDto>();
        CreateMap<CreateRoleRequestDto, Role>();

        // User ? response (roles resolved via UserRoles nav)
        CreateMap<User, UserResponseDto>()
            .ForMember(dest => dest.Roles,
                opt => opt.MapFrom(src => src.UserRoles.Select(ur => ur.Role.RoleName)));

        // Register: hash is handled in the service layer, map only email
        CreateMap<RegisterUserRequestDto, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
    }
}

using AutoMapper;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Automapper;

public class AddressProfile : Profile
{
    public AddressProfile()
    {
        CreateMap<AddressRequestDto, Address>()
            .ForMember(dest => dest.AddressId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

        CreateMap<Address, AddressResponseDto>();
    }
}

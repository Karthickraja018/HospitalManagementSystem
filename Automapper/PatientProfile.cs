using AutoMapper;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Automapper;

public class PatientProfile : Profile
{
    public PatientProfile()
    {
        // Patient
        CreateMap<CreatePatientRequestDto, Patient>()
            .ForMember(dest => dest.Address, opt => opt.Ignore())
            .ForMember(dest => dest.AddressId, opt => opt.Ignore());

        CreateMap<UpdatePatientRequestDto, Patient>()
            .ForMember(dest => dest.Address, opt => opt.Ignore())
            .ForMember(dest => dest.AddressId, opt => opt.Ignore());

        CreateMap<Patient, PatientResponseDto>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address));

        CreateMap<Patient, PatientSummaryDto>();

        // PatientAllergy
        CreateMap<CreatePatientAllergyRequestDto, PatientAllergy>();
        CreateMap<PatientAllergy, PatientAllergyResponseDto>();
    }
}

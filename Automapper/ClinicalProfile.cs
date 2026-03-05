using AutoMapper;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Automapper;

public class ClinicalProfile : Profile
{
    public ClinicalProfile()
    {
        // ICD Code
        CreateMap<CreateICDCodeRequestDto, ICDCode>();
        CreateMap<ICDCode, ICDCodeResponseDto>();

        // Consultation
        CreateMap<CreateConsultationRequestDto, Consultation>();
        CreateMap<UpdateConsultationRequestDto, Consultation>();

        CreateMap<Consultation, ConsultationResponseDto>()
            .ForMember(dest => dest.ICDCode,
                opt => opt.MapFrom(src => src.ICDCode != null ? src.ICDCode.Code : null))
            .ForMember(dest => dest.ICDDescription,
                opt => opt.MapFrom(src => src.ICDCode != null ? src.ICDCode.Description : null))
            .ForMember(dest => dest.Vitals, opt => opt.MapFrom(src => src.PatientVitals))
            .ForMember(dest => dest.Prescriptions, opt => opt.MapFrom(src => src.Prescriptions))
            .ForMember(dest => dest.OrderedTests, opt => opt.MapFrom(src => src.OrderedTests));

        // PatientVital
        CreateMap<CreatePatientVitalRequestDto, PatientVital>();
        CreateMap<PatientVital, PatientVitalResponseDto>();
    }
}

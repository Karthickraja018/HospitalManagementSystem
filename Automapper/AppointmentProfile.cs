using AutoMapper;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Automapper;

public class AppointmentProfile : Profile
{
    public AppointmentProfile()
    {
        CreateMap<CreateAppointmentRequestDto, Appointment>();
        CreateMap<UpdateAppointmentRequestDto, Appointment>();

        CreateMap<Appointment, AppointmentResponseDto>()
            .ForMember(dest => dest.Patient, opt => opt.MapFrom(src => src.Patient))
            .ForMember(dest => dest.Doctor, opt => opt.MapFrom(src => src.Doctor))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.StatusName));
    }
}

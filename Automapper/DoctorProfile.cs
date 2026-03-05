using AutoMapper;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Automapper;

public class DoctorProfile : Profile
{
    public DoctorProfile()
    {
        // Doctor
        CreateMap<CreateDoctorRequestDto, Doctor>()
            .ForMember(dest => dest.Address, opt => opt.Ignore())
            .ForMember(dest => dest.AddressId, opt => opt.Ignore());

        CreateMap<UpdateDoctorRequestDto, Doctor>()
            .ForMember(dest => dest.Address, opt => opt.Ignore())
            .ForMember(dest => dest.AddressId, opt => opt.Ignore());

        CreateMap<Doctor, DoctorResponseDto>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
            .ForMember(dest => dest.Departments,
                opt => opt.MapFrom(src => src.DoctorDepartments.Select(dd => dd.Department.DepartmentName)));

        CreateMap<Doctor, DoctorSummaryDto>();

        // Department
        CreateMap<CreateDepartmentRequestDto, Department>();
        CreateMap<Department, DepartmentResponseDto>();

        // DoctorSchedule
        CreateMap<CreateDoctorScheduleRequestDto, DoctorSchedule>();
        CreateMap<DoctorSchedule, DoctorScheduleResponseDto>()
            .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.FullName));
    }
}

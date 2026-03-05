using AutoMapper;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Automapper;

public class PharmacyProfile : Profile
{
    public PharmacyProfile()
    {
        // Medicine
        CreateMap<CreateMedicineRequestDto, Medicine>();
        CreateMap<Medicine, MedicineResponseDto>();

        // Prescription
        CreateMap<CreatePrescriptionRequestDto, Prescription>();
        CreateMap<Prescription, PrescriptionResponseDto>()
            .ForMember(dest => dest.MedicineName, opt => opt.MapFrom(src => src.Medicine.MedicineName));

        // LabTest
        CreateMap<CreateLabTestRequestDto, LabTest>();
        CreateMap<LabTest, LabTestResponseDto>();

        // OrderedTest
        CreateMap<CreateOrderedTestRequestDto, OrderedTest>();
        CreateMap<UpdateOrderedTestRequestDto, OrderedTest>();
        CreateMap<OrderedTest, OrderedTestResponseDto>()
            .ForMember(dest => dest.TestName, opt => opt.MapFrom(src => src.LabTest.TestName));
    }
}

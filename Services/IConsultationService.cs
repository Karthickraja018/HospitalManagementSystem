using HospitalManagementSystem.Common;
using HospitalManagementSystem.DTOs;

namespace HospitalManagementSystem.Services;

public interface IConsultationService
{
    Task<ServiceResult<ConsultationResponseDto>> GetByIdAsync(int consultationId);
    Task<ServiceResult<ConsultationResponseDto>> GetByAppointmentIdAsync(int appointmentId);
    Task<ServiceResult<IEnumerable<ConsultationResponseDto>>> GetByPatientIdAsync(int patientId);
    Task<ServiceResult<ConsultationResponseDto>> CreateAsync(CreateConsultationRequestDto dto);
    Task<ServiceResult<ConsultationResponseDto>> UpdateAsync(int consultationId, UpdateConsultationRequestDto dto);
}

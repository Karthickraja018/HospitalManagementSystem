using HospitalManagementSystem.Common;
using HospitalManagementSystem.DTOs;

namespace HospitalManagementSystem.Services;

public interface IAppointmentService
{
    Task<ServiceResult<IEnumerable<AppointmentResponseDto>>> GetAllAsync();
    Task<ServiceResult<AppointmentResponseDto>> GetByIdAsync(int appointmentId);
    Task<ServiceResult<IEnumerable<AppointmentResponseDto>>> GetByPatientIdAsync(int patientId);
    Task<ServiceResult<IEnumerable<AppointmentResponseDto>>> GetByDoctorIdAsync(int doctorId);
    Task<ServiceResult<AppointmentResponseDto>> CreateAsync(CreateAppointmentRequestDto dto);
    Task<ServiceResult<AppointmentResponseDto>> UpdateAsync(int appointmentId, UpdateAppointmentRequestDto dto);
    Task<ServiceResult<bool>> CancelAsync(int appointmentId);
}

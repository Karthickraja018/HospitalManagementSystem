using HospitalManagementSystem.Common;
using HospitalManagementSystem.DTOs;

namespace HospitalManagementSystem.Services;

public interface IDoctorService
{
    Task<ServiceResult<DoctorResponseDto>> GetByIdAsync(int doctorId);
    Task<ServiceResult<IEnumerable<DoctorSummaryDto>>> GetAllAsync();
    Task<ServiceResult<DoctorResponseDto>> CreateAsync(CreateDoctorRequestDto dto);
    Task<ServiceResult<DoctorResponseDto>> UpdateAsync(int doctorId, UpdateDoctorRequestDto dto);
    Task<ServiceResult<bool>> SoftDeleteAsync(int doctorId);
}

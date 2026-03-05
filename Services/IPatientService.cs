using HospitalManagementSystem.Common;
using HospitalManagementSystem.DTOs;

namespace HospitalManagementSystem.Services;

public interface IPatientService
{
    Task<ServiceResult<PatientResponseDto>> GetByIdAsync(int patientId);
    Task<ServiceResult<IEnumerable<PatientSummaryDto>>> GetAllAsync(bool includeDeleted = false);
    Task<ServiceResult<PatientResponseDto>> CreateAsync(CreatePatientRequestDto dto);
    Task<ServiceResult<PatientResponseDto>> UpdateAsync(int patientId, UpdatePatientRequestDto dto);
    Task<ServiceResult<bool>> SoftDeleteAsync(int patientId);
}

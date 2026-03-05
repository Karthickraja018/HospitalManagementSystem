using HospitalManagementSystem.Common;
using HospitalManagementSystem.DTOs;

namespace HospitalManagementSystem.Services;

public interface IUserService
{
    Task<ServiceResult<UserResponseDto>> GetByIdAsync(int userId);
    Task<ServiceResult<IEnumerable<UserResponseDto>>> GetAllAsync();
    Task<ServiceResult<UserResponseDto>> RegisterPatientUserAsync(RegisterUserRequestDto dto);
    Task<ServiceResult<UserResponseDto>> CreateUserAsync(RegisterUserRequestDto dto, string roleName);
    Task<ServiceResult<UserResponseDto>> AssignRoleAsync(AssignRoleRequestDto dto);
    Task<ServiceResult<bool>> DeactivateAsync(int userId);
}

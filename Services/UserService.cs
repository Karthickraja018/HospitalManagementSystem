using AutoMapper;
using HospitalManagementSystem.Common;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Services;

public class UserService(AppDbContext db, IMapper mapper) : IUserService
{
    public async Task<ServiceResult<UserResponseDto>> GetByIdAsync(int userId)
    {
        var user = await db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserId == userId && !u.IsDeleted);

        if (user is null)
            return ServiceResult<UserResponseDto>.Failure("User not found.", 404);

        return ServiceResult<UserResponseDto>.Success(mapper.Map<UserResponseDto>(user));
    }

    public async Task<ServiceResult<IEnumerable<UserResponseDto>>> GetAllAsync()
    {
        var users = await db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Where(u => !u.IsDeleted)
            .ToListAsync();

        return ServiceResult<IEnumerable<UserResponseDto>>.Success(mapper.Map<IEnumerable<UserResponseDto>>(users));
    }

    public Task<ServiceResult<UserResponseDto>> RegisterPatientUserAsync(RegisterUserRequestDto dto) =>
        CreateUserAsync(dto, "Patient");

    public async Task<ServiceResult<UserResponseDto>> CreateUserAsync(RegisterUserRequestDto dto, string roleName)
    {
        if (await db.Users.AnyAsync(u => u.Email == dto.Email))
            return ServiceResult<UserResponseDto>.Failure("Email already in use.");

        var role = await db.Roles.FirstOrDefaultAsync(r => r.RoleName == roleName);
        if (role is null)
            return ServiceResult<UserResponseDto>.Failure($"Role '{roleName}' not found.", 404);

        var user = mapper.Map<User>(dto);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        db.UserRoles.Add(new UserRole { UserId = user.UserId, RoleId = role.RoleId });
        await db.SaveChangesAsync();

        await db.Entry(user).Collection(u => u.UserRoles).Query()
            .Include(ur => ur.Role).LoadAsync();

        return ServiceResult<UserResponseDto>.Success(mapper.Map<UserResponseDto>(user), 201);
    }

    public async Task<ServiceResult<UserResponseDto>> AssignRoleAsync(AssignRoleRequestDto dto)
    {
        var user = await db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserId == dto.UserId && !u.IsDeleted);

        if (user is null)
            return ServiceResult<UserResponseDto>.Failure("User not found.", 404);

        var role = await db.Roles.FindAsync(dto.RoleId);
        if (role is null)
            return ServiceResult<UserResponseDto>.Failure("Role not found.", 404);

        if (user.UserRoles.Any(ur => ur.RoleId == dto.RoleId))
            return ServiceResult<UserResponseDto>.Failure("Role already assigned.");

        db.UserRoles.Add(new UserRole { UserId = dto.UserId, RoleId = dto.RoleId });
        await db.SaveChangesAsync();

        await db.Entry(user).Collection(u => u.UserRoles).Query()
            .Include(ur => ur.Role).LoadAsync();

        return ServiceResult<UserResponseDto>.Success(mapper.Map<UserResponseDto>(user));
    }

    public async Task<ServiceResult<bool>> DeactivateAsync(int userId)
    {
        var user = await db.Users.FindAsync(userId);
        if (user is null || user.IsDeleted)
            return ServiceResult<bool>.Failure("User not found.", 404);

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return ServiceResult<bool>.Success(true);
    }
}

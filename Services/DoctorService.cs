using AutoMapper;
using HospitalManagementSystem.Common;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Services;

public class DoctorService(AppDbContext db, IMapper mapper) : IDoctorService
{
    public async Task<ServiceResult<DoctorResponseDto>> GetByIdAsync(int doctorId)
    {
        var doctor = await db.Doctors
            .Include(d => d.Address)
            .Include(d => d.DoctorDepartments).ThenInclude(dd => dd.Department)
            .FirstOrDefaultAsync(d => d.DoctorId == doctorId && !d.IsDeleted);

        if (doctor is null)
            return ServiceResult<DoctorResponseDto>.Failure("Doctor not found.", 404);

        return ServiceResult<DoctorResponseDto>.Success(mapper.Map<DoctorResponseDto>(doctor));
    }

    public async Task<ServiceResult<IEnumerable<DoctorSummaryDto>>> GetAllAsync()
    {
        var doctors = await db.Doctors
            .Where(d => !d.IsDeleted)
            .ToListAsync();

        return ServiceResult<IEnumerable<DoctorSummaryDto>>.Success(mapper.Map<IEnumerable<DoctorSummaryDto>>(doctors));
    }

    public async Task<ServiceResult<DoctorResponseDto>> CreateAsync(CreateDoctorRequestDto dto)
    {
        if (!await db.Users.AnyAsync(u => u.UserId == dto.UserId && !u.IsDeleted))
            return ServiceResult<DoctorResponseDto>.Failure("User not found.", 404);

        if (await db.Doctors.AnyAsync(d => d.LicenseNumber == dto.LicenseNumber))
            return ServiceResult<DoctorResponseDto>.Failure("License number already exists.");

        Address? address = null;
        if (dto.Address is not null)
        {
            address = mapper.Map<Address>(dto.Address);
            db.Addresses.Add(address);
            await db.SaveChangesAsync();
        }

        var doctor = mapper.Map<Doctor>(dto);
        doctor.AddressId = address?.AddressId;

        db.Doctors.Add(doctor);
        await db.SaveChangesAsync();

        // Assign Doctor role to the user
        var doctorRole = await db.Roles.FirstOrDefaultAsync(r => r.RoleName == "Doctor");
        if (doctorRole is not null && !await db.UserRoles.AnyAsync(ur => ur.UserId == dto.UserId && ur.RoleId == doctorRole.RoleId))
        {
            db.UserRoles.Add(new UserRole { UserId = dto.UserId, RoleId = doctorRole.RoleId });
            await db.SaveChangesAsync();
        }

        doctor.Address = address;
        doctor.DoctorDepartments = [];
        return ServiceResult<DoctorResponseDto>.Success(mapper.Map<DoctorResponseDto>(doctor), 201);
    }

    public async Task<ServiceResult<DoctorResponseDto>> UpdateAsync(int doctorId, UpdateDoctorRequestDto dto)
    {
        var doctor = await db.Doctors
            .Include(d => d.Address)
            .Include(d => d.DoctorDepartments).ThenInclude(dd => dd.Department)
            .FirstOrDefaultAsync(d => d.DoctorId == doctorId && !d.IsDeleted);

        if (doctor is null)
            return ServiceResult<DoctorResponseDto>.Failure("Doctor not found.", 404);

        mapper.Map(dto, doctor);

        if (dto.Address is not null)
        {
            if (doctor.Address is not null)
                mapper.Map(dto.Address, doctor.Address);
            else
            {
                var address = mapper.Map<Address>(dto.Address);
                db.Addresses.Add(address);
                await db.SaveChangesAsync();
                doctor.AddressId = address.AddressId;
                doctor.Address = address;
            }
        }

        await db.SaveChangesAsync();

        return ServiceResult<DoctorResponseDto>.Success(mapper.Map<DoctorResponseDto>(doctor));
    }

    public async Task<ServiceResult<bool>> SoftDeleteAsync(int doctorId)
    {
        var doctor = await db.Doctors.FindAsync(doctorId);
        if (doctor is null || doctor.IsDeleted)
            return ServiceResult<bool>.Failure("Doctor not found.", 404);

        doctor.IsDeleted = true;
        doctor.IsActive = false;
        await db.SaveChangesAsync();

        return ServiceResult<bool>.Success(true);
    }
}

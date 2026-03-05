using AutoMapper;
using HospitalManagementSystem.Common;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Services;

public class PatientService(AppDbContext db, IMapper mapper) : IPatientService
{
    public async Task<ServiceResult<PatientResponseDto>> GetByIdAsync(int patientId)
    {
        var patient = await db.Patients
            .Include(p => p.Address)
            .FirstOrDefaultAsync(p => p.PatientId == patientId);

        if (patient is null)
            return ServiceResult<PatientResponseDto>.Failure("Patient not found.", 404);

        return ServiceResult<PatientResponseDto>.Success(mapper.Map<PatientResponseDto>(patient));
    }

    public async Task<ServiceResult<IEnumerable<PatientSummaryDto>>> GetAllAsync(bool includeDeleted = false)
    {
        var query = db.Patients.AsQueryable();

        if (!includeDeleted)
            query = query.Where(p => !p.IsDeleted);

        var patients = await query.ToListAsync();

        return ServiceResult<IEnumerable<PatientSummaryDto>>.Success(mapper.Map<IEnumerable<PatientSummaryDto>>(patients));
    }

    public async Task<ServiceResult<PatientResponseDto>> CreateAsync(CreatePatientRequestDto dto)
    {
        if (!await db.Users.AnyAsync(u => u.UserId == dto.UserId && !u.IsDeleted))
            return ServiceResult<PatientResponseDto>.Failure("User not found.", 404);

        if (await db.Patients.AnyAsync(p => p.MRN == dto.MRN))
            return ServiceResult<PatientResponseDto>.Failure("MRN already exists.");

        var address = mapper.Map<Address>(dto.Address);
        db.Addresses.Add(address);
        await db.SaveChangesAsync();

        var patient = mapper.Map<Patient>(dto);
        patient.AddressId = address.AddressId;

        db.Patients.Add(patient);
        await db.SaveChangesAsync();

        patient.Address = address;
        return ServiceResult<PatientResponseDto>.Success(mapper.Map<PatientResponseDto>(patient), 201);
    }

    public async Task<ServiceResult<PatientResponseDto>> UpdateAsync(int patientId, UpdatePatientRequestDto dto)
    {
        var patient = await db.Patients
            .Include(p => p.Address)
            .FirstOrDefaultAsync(p => p.PatientId == patientId);

        if (patient is null)
            return ServiceResult<PatientResponseDto>.Failure("Patient not found.", 404);

        mapper.Map(dto, patient);
        mapper.Map(dto.Address, patient.Address);

        await db.SaveChangesAsync();

        return ServiceResult<PatientResponseDto>.Success(mapper.Map<PatientResponseDto>(patient));
    }

    public async Task<ServiceResult<bool>> SoftDeleteAsync(int patientId)
    {
        var patient = await db.Patients.FindAsync(patientId);
        if (patient is null || patient.IsDeleted)
            return ServiceResult<bool>.Failure("Patient not found.", 404);

        patient.IsDeleted = true;
        await db.SaveChangesAsync();

        return ServiceResult<bool>.Success(true);
    }
}

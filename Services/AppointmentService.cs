using AutoMapper;
using HospitalManagementSystem.Common;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Services;

public class AppointmentService(AppDbContext db, IMapper mapper) : IAppointmentService
{
    private IQueryable<Appointment> QueryWithIncludes() =>
        db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Status)
            .Where(a => !a.IsDeleted);

    public async Task<ServiceResult<IEnumerable<AppointmentResponseDto>>> GetAllAsync()
    {
        var appointments = await QueryWithIncludes().ToListAsync();
        return ServiceResult<IEnumerable<AppointmentResponseDto>>.Success(
            mapper.Map<IEnumerable<AppointmentResponseDto>>(appointments));
    }

    public async Task<ServiceResult<AppointmentResponseDto>> GetByIdAsync(int appointmentId)
    {
        var appointment = await QueryWithIncludes()
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

        if (appointment is null)
            return ServiceResult<AppointmentResponseDto>.Failure("Appointment not found.", 404);

        return ServiceResult<AppointmentResponseDto>.Success(mapper.Map<AppointmentResponseDto>(appointment));
    }

    public async Task<ServiceResult<IEnumerable<AppointmentResponseDto>>> GetByPatientIdAsync(int patientId)
    {
        var appointments = await QueryWithIncludes()
            .Where(a => a.PatientId == patientId)
            .ToListAsync();

        return ServiceResult<IEnumerable<AppointmentResponseDto>>.Success(
            mapper.Map<IEnumerable<AppointmentResponseDto>>(appointments));
    }

    public async Task<ServiceResult<IEnumerable<AppointmentResponseDto>>> GetByDoctorIdAsync(int doctorId)
    {
        var appointments = await QueryWithIncludes()
            .Where(a => a.DoctorId == doctorId)
            .ToListAsync();

        return ServiceResult<IEnumerable<AppointmentResponseDto>>.Success(
            mapper.Map<IEnumerable<AppointmentResponseDto>>(appointments));
    }

    public async Task<ServiceResult<AppointmentResponseDto>> CreateAsync(CreateAppointmentRequestDto dto)
    {
        if (!await db.Patients.AnyAsync(p => p.PatientId == dto.PatientId && !p.IsDeleted))
            return ServiceResult<AppointmentResponseDto>.Failure("Patient not found.", 404);

        if (!await db.Doctors.AnyAsync(d => d.DoctorId == dto.DoctorId && !d.IsDeleted))
            return ServiceResult<AppointmentResponseDto>.Failure("Doctor not found.", 404);

        if (!await db.AppointmentStatuses.AnyAsync(s => s.StatusId == dto.StatusId))
            return ServiceResult<AppointmentResponseDto>.Failure("Appointment status not found.", 404);

        if (dto.AppointmentEnd <= dto.AppointmentStart)
            return ServiceResult<AppointmentResponseDto>.Failure("End time must be after start time.");

        var appointment = mapper.Map<Appointment>(dto);
        db.Appointments.Add(appointment);
        await db.SaveChangesAsync();

        var created = await QueryWithIncludes()
            .FirstAsync(a => a.AppointmentId == appointment.AppointmentId);

        return ServiceResult<AppointmentResponseDto>.Success(mapper.Map<AppointmentResponseDto>(created), 201);
    }

    public async Task<ServiceResult<AppointmentResponseDto>> UpdateAsync(int appointmentId, UpdateAppointmentRequestDto dto)
    {
        var appointment = await QueryWithIncludes()
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

        if (appointment is null)
            return ServiceResult<AppointmentResponseDto>.Failure("Appointment not found.", 404);

        if (!await db.AppointmentStatuses.AnyAsync(s => s.StatusId == dto.StatusId))
            return ServiceResult<AppointmentResponseDto>.Failure("Appointment status not found.", 404);

        if (dto.AppointmentEnd <= dto.AppointmentStart)
            return ServiceResult<AppointmentResponseDto>.Failure("End time must be after start time.");

        mapper.Map(dto, appointment);
        await db.SaveChangesAsync();

        var updated = await QueryWithIncludes()
            .FirstAsync(a => a.AppointmentId == appointmentId);

        return ServiceResult<AppointmentResponseDto>.Success(mapper.Map<AppointmentResponseDto>(updated));
    }

    public async Task<ServiceResult<bool>> CancelAsync(int appointmentId)
    {
        var appointment = await db.Appointments.FindAsync(appointmentId);

        if (appointment is null || appointment.IsDeleted)
            return ServiceResult<bool>.Failure("Appointment not found.", 404);

        appointment.IsDeleted = true;
        await db.SaveChangesAsync();

        return ServiceResult<bool>.Success(true);
    }
}

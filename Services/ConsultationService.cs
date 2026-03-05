using AutoMapper;
using HospitalManagementSystem.Common;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Services;

public class ConsultationService(AppDbContext db, IMapper mapper) : IConsultationService
{
    private IQueryable<Consultation> QueryWithIncludes() =>
        db.Consultations
            .Include(c => c.ICDCode)
            .Include(c => c.PatientVitals)
            .Include(c => c.Prescriptions).ThenInclude(p => p.Medicine)
            .Include(c => c.OrderedTests).ThenInclude(o => o.LabTest);

    public async Task<ServiceResult<ConsultationResponseDto>> GetByIdAsync(int consultationId)
    {
        var consultation = await QueryWithIncludes()
            .FirstOrDefaultAsync(c => c.ConsultationId == consultationId);

        if (consultation is null)
            return ServiceResult<ConsultationResponseDto>.Failure("Consultation not found.", 404);

        return ServiceResult<ConsultationResponseDto>.Success(mapper.Map<ConsultationResponseDto>(consultation));
    }

    public async Task<ServiceResult<ConsultationResponseDto>> GetByAppointmentIdAsync(int appointmentId)
    {
        var consultation = await QueryWithIncludes()
            .FirstOrDefaultAsync(c => c.AppointmentId == appointmentId);

        if (consultation is null)
            return ServiceResult<ConsultationResponseDto>.Failure("Consultation not found for this appointment.", 404);

        return ServiceResult<ConsultationResponseDto>.Success(mapper.Map<ConsultationResponseDto>(consultation));
    }

    public async Task<ServiceResult<IEnumerable<ConsultationResponseDto>>> GetByPatientIdAsync(int patientId)
    {
        var consultations = await QueryWithIncludes()
            .Where(c => c.Appointment.PatientId == patientId)
            .Include(c => c.Appointment)
            .ToListAsync();

        return ServiceResult<IEnumerable<ConsultationResponseDto>>.Success(
            mapper.Map<IEnumerable<ConsultationResponseDto>>(consultations));
    }

    public async Task<ServiceResult<ConsultationResponseDto>> CreateAsync(CreateConsultationRequestDto dto)
    {
        var appointment = await db.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == dto.AppointmentId && !a.IsDeleted);

        if (appointment is null)
            return ServiceResult<ConsultationResponseDto>.Failure("Appointment not found.", 404);

        if (await db.Consultations.AnyAsync(c => c.AppointmentId == dto.AppointmentId))
            return ServiceResult<ConsultationResponseDto>.Failure("A consultation already exists for this appointment.");

        if (dto.ICDId.HasValue && !await db.ICDCodes.AnyAsync(i => i.ICDId == dto.ICDId))
            return ServiceResult<ConsultationResponseDto>.Failure("ICD code not found.", 404);

        var consultation = mapper.Map<Consultation>(dto);
        db.Consultations.Add(consultation);
        await db.SaveChangesAsync();

        var created = await QueryWithIncludes()
            .FirstAsync(c => c.ConsultationId == consultation.ConsultationId);

        return ServiceResult<ConsultationResponseDto>.Success(mapper.Map<ConsultationResponseDto>(created), 201);
    }

    public async Task<ServiceResult<ConsultationResponseDto>> UpdateAsync(int consultationId, UpdateConsultationRequestDto dto)
    {
        var consultation = await QueryWithIncludes()
            .FirstOrDefaultAsync(c => c.ConsultationId == consultationId);

        if (consultation is null)
            return ServiceResult<ConsultationResponseDto>.Failure("Consultation not found.", 404);

        if (dto.ICDId.HasValue && !await db.ICDCodes.AnyAsync(i => i.ICDId == dto.ICDId))
            return ServiceResult<ConsultationResponseDto>.Failure("ICD code not found.", 404);

        mapper.Map(dto, consultation);
        await db.SaveChangesAsync();

        var updated = await QueryWithIncludes()
            .FirstAsync(c => c.ConsultationId == consultationId);

        return ServiceResult<ConsultationResponseDto>.Success(mapper.Map<ConsultationResponseDto>(updated));
    }
}

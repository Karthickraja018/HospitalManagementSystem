using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers;

/// <summary>Manages clinical consultations linked to appointments.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConsultationsController(IConsultationService consultationService) : ControllerBase
{
    /// <summary>Returns a consultation by its ID.</summary>
    /// <param name="id">The consultation ID.</param>
    /// <response code="200">Consultation details including vitals, prescriptions, and ordered tests.</response>
    /// <response code="404">Consultation not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ConsultationResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await consultationService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return Ok(result.Data);
    }

    /// <summary>Returns the consultation linked to a specific appointment.</summary>
    /// <param name="appointmentId">The appointment ID.</param>
    /// <response code="200">Consultation details.</response>
    /// <response code="404">No consultation found for this appointment.</response>
    [HttpGet("appointment/{appointmentId:int}")]
    [ProducesResponseType(typeof(ConsultationResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByAppointment(int appointmentId)
    {
        var result = await consultationService.GetByAppointmentIdAsync(appointmentId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return Ok(result.Data);
    }

    /// <summary>Returns all consultations for a specific patient.</summary>
    /// <param name="patientId">The patient ID.</param>
    /// <response code="200">List of consultations.</response>
    [HttpGet("patient/{patientId:int}")]
    [ProducesResponseType(typeof(IEnumerable<ConsultationResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByPatient(int patientId)
    {
        var result = await consultationService.GetByPatientIdAsync(patientId);
        return Ok(result.Data);
    }

    /// <summary>Creates a new consultation for an appointment.</summary>
    /// <response code="201">Consultation created successfully.</response>
    /// <response code="400">Appointment already has a consultation or invalid ICD code.</response>
    /// <response code="404">Appointment or ICD code not found.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ConsultationResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] CreateConsultationRequestDto dto)
    {
        var result = await consultationService.CreateAsync(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return StatusCode(result.StatusCode, result.Data);
    }

    /// <summary>Updates an existing consultation's clinical notes and ICD code.</summary>
    /// <param name="id">The consultation ID.</param>
    /// <response code="200">Consultation updated successfully.</response>
    /// <response code="404">Consultation or ICD code not found.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ConsultationResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateConsultationRequestDto dto)
    {
        var result = await consultationService.UpdateAsync(id, dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return Ok(result.Data);
    }
}

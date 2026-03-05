using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers;

/// <summary>Manages appointments between patients and doctors.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AppointmentsController(IAppointmentService appointmentService) : ControllerBase
{
    /// <summary>Returns all active appointments.</summary>
    /// <response code="200">List of appointments.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AppointmentResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await appointmentService.GetAllAsync();
        return Ok(result.Data);
    }

    /// <summary>Returns a single appointment by ID.</summary>
    /// <param name="id">The appointment ID.</param>
    /// <response code="200">Appointment details.</response>
    /// <response code="404">Appointment not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AppointmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await appointmentService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return Ok(result.Data);
    }

    /// <summary>Returns all appointments for a specific patient.</summary>
    /// <param name="patientId">The patient ID.</param>
    /// <response code="200">List of appointments for the patient.</response>
    [HttpGet("patient/{patientId:int}")]
    [ProducesResponseType(typeof(IEnumerable<AppointmentResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByPatient(int patientId)
    {
        var result = await appointmentService.GetByPatientIdAsync(patientId);
        return Ok(result.Data);
    }

    /// <summary>Returns all appointments for a specific doctor.</summary>
    /// <param name="doctorId">The doctor ID.</param>
    /// <response code="200">List of appointments for the doctor.</response>
    [HttpGet("doctor/{doctorId:int}")]
    [ProducesResponseType(typeof(IEnumerable<AppointmentResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByDoctor(int doctorId)
    {
        var result = await appointmentService.GetByDoctorIdAsync(doctorId);
        return Ok(result.Data);
    }

    /// <summary>Books a new appointment.</summary>
    /// <response code="201">Appointment created successfully.</response>
    /// <response code="400">Validation error or invalid time range.</response>
    /// <response code="404">Patient, doctor, or status not found.</response>
    [HttpPost]
    [ProducesResponseType(typeof(AppointmentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentRequestDto dto)
    {
        var result = await appointmentService.CreateAsync(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return StatusCode(result.StatusCode, result.Data);
    }

    /// <summary>Updates an existing appointment's status, time, or reason.</summary>
    /// <param name="id">The appointment ID.</param>
    /// <response code="200">Appointment updated successfully.</response>
    /// <response code="400">Validation error or invalid time range.</response>
    /// <response code="404">Appointment or status not found.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AppointmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentRequestDto dto)
    {
        var result = await appointmentService.UpdateAsync(id, dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return Ok(result.Data);
    }

    /// <summary>Cancels (soft-deletes) an appointment.</summary>
    /// <param name="id">The appointment ID.</param>
    /// <response code="204">Appointment cancelled successfully.</response>
    /// <response code="404">Appointment not found.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await appointmentService.CancelAsync(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return NoContent();
    }
}

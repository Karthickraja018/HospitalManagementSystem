using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers;

/// <summary>Manages patient records.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PatientsController(IPatientService patientService) : ControllerBase
{
    /// <summary>Returns a list of all patients. By default excludes soft-deleted records.</summary>
    /// <param name="includeDeleted">Set to true to include soft-deleted patients.</param>
    /// <response code="200">List of patient summaries.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PatientSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] bool includeDeleted = false)
    {
        var result = await patientService.GetAllAsync(includeDeleted);
        return Ok(result.Data);
    }

    /// <summary>Returns a single patient by ID.</summary>
    /// <param name="id">The patient ID.</param>
    /// <response code="200">Patient details.</response>
    /// <response code="404">Patient not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PatientResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await patientService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return Ok(result.Data);
    }

    /// <summary>Creates a new patient profile (called after user self-registers).</summary>
    /// <response code="201">Patient created successfully.</response>
    /// <response code="400">Validation error or duplicate MRN.</response>
    /// <response code="404">User not found.</response>
    [HttpPost]
    [ProducesResponseType(typeof(PatientResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] CreatePatientRequestDto dto)
    {
        var result = await patientService.CreateAsync(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return StatusCode(result.StatusCode, result.Data);
    }

    /// <summary>Updates an existing patient's details.</summary>
    /// <param name="id">The patient ID.</param>
    /// <response code="200">Patient updated successfully.</response>
    /// <response code="404">Patient not found.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(PatientResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientRequestDto dto)
    {
        var result = await patientService.UpdateAsync(id, dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return Ok(result.Data);
    }

    /// <summary>Soft-deletes a patient record.</summary>
    /// <param name="id">The patient ID.</param>
    /// <response code="204">Patient deleted successfully.</response>
    /// <response code="404">Patient not found.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await patientService.SoftDeleteAsync(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return NoContent();
    }
}

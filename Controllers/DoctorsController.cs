using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers;

/// <summary>Manages doctor records. Doctor creation is restricted to admins.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DoctorsController(IDoctorService doctorService) : ControllerBase
{
    /// <summary>Returns a list of all active doctors.</summary>
    /// <response code="200">List of doctor summaries.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DoctorSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await doctorService.GetAllAsync();
        return Ok(result.Data);
    }

    /// <summary>Returns a single doctor by ID.</summary>
    /// <param name="id">The doctor ID.</param>
    /// <response code="200">Doctor details with departments.</response>
    /// <response code="404">Doctor not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DoctorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await doctorService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return Ok(result.Data);
    }

    /// <summary>Creates a new doctor profile. Admin only.</summary>
    /// <response code="201">Doctor created successfully.</response>
    /// <response code="400">Validation error or duplicate license number.</response>
    /// <response code="404">User not found.</response>
    [HttpPost]
    [ProducesResponseType(typeof(DoctorResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] CreateDoctorRequestDto dto)
    {
        var result = await doctorService.CreateAsync(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return StatusCode(result.StatusCode, result.Data);
    }

    /// <summary>Updates an existing doctor's details.</summary>
    /// <param name="id">The doctor ID.</param>
    /// <response code="200">Doctor updated successfully.</response>
    /// <response code="404">Doctor not found.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(DoctorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDoctorRequestDto dto)
    {
        var result = await doctorService.UpdateAsync(id, dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return Ok(result.Data);
    }

    /// <summary>Soft-deletes (deactivates) a doctor record.</summary>
    /// <param name="id">The doctor ID.</param>
    /// <response code="204">Doctor deleted successfully.</response>
    /// <response code="404">Doctor not found.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await doctorService.SoftDeleteAsync(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return NoContent();
    }
}

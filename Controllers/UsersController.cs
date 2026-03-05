using HospitalManagementSystem.DTOs;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
    // POST api/users/register  — public, patient self-registration
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequestDto dto)
    {
        var result = await userService.RegisterPatientUserAsync(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return StatusCode(result.StatusCode, result.Data);
    }

    // POST api/users/create-doctor  — admin only
    [HttpPost("create-doctor")]
    public async Task<IActionResult> CreateDoctorUser([FromBody] RegisterUserRequestDto dto)
    {
        var result = await userService.CreateUserAsync(dto, "Doctor");
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return StatusCode(result.StatusCode, result.Data);
    }

    // GET api/users
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await userService.GetAllAsync();
        return Ok(result.Data);
    }

    // GET api/users/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await userService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return Ok(result.Data);
    }

    // POST api/users/assign-role
    [HttpPost("assign-role")]
    public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequestDto dto)
    {
        var result = await userService.AssignRoleAsync(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return Ok(result.Data);
    }

    // DELETE api/users/5/deactivate
    [HttpDelete("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var result = await userService.DeactivateAsync(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.ErrorMessage });

        return NoContent();
    }
}

using Microsoft.AspNetCore.Mvc;
using UniversityERP.Infrastructure.Dtos.FacultyDtos;
using UniversityERP.Infrastructure.Services.Abstractions;

namespace UniversityERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FacultiesController(IFacultyService _service) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("/{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }


    [HttpPost]
    public async Task<IActionResult> CreateFaculty(FacultyCreateDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateFaculty(FacultyUpdateDto dto)
    {
        var result = await _service.UpdateAsync(dto);
        return Ok(result);
    }

    [HttpDelete("/{id}")]
    public async Task<IActionResult> DeleteFaculty([FromRoute] int id)
    {
        var result = await _service.DeleteAsync(id);
        return Ok(result);
    }
}

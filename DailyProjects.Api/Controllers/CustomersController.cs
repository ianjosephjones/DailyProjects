using DailyProjects.Application.DTOs;
using DailyProjects.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DailyProjects.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(ICustomerService svc) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAll()
        => Ok(await svc.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> GetById(int id)
        => (await svc.GetByIdAsync(id)) is { } dto ? Ok(dto) : NotFound();

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CustomerDto dto)
    {
        var created = await svc.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await svc.DeleteAsync(id) ? NoContent() : NotFound();
}

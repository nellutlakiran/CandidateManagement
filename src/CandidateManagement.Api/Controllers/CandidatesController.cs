using CandidateManagement.Api.Models;
using CandidateManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CandidateManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CandidatesController(ICandidateService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Candidate>>> GetAll() =>
        Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Candidate>> GetById(int id)
    {
        var candidate = await service.GetByIdAsync(id);
        return candidate is null ? NotFound() : Ok(candidate);
    }

    [HttpPost]
    public async Task<ActionResult<Candidate>> Create(Candidate candidate)
    {
        var created = await service.CreateAsync(candidate);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Candidate candidate) =>
        await service.UpdateAsync(id, candidate) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await service.DeleteAsync(id) ? NoContent() : NotFound();
}

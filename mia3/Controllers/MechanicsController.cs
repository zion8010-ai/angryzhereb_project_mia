using AutoMapper;
using mia3.DTOs;
using mia3.Models;
using mia3.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace mia3.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MechanicsController : ControllerBase
{
    private readonly IMechanicRepository _mechanics;
    private readonly IMapper _mapper;

    public MechanicsController(IMechanicRepository mechanics, IMapper mapper)
    {
        _mechanics = mechanics;
        _mapper = mapper;
    }
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateMechanicDto dto)
    {
        var mechanic = _mapper.Map<Mechanic>(dto);
        var created = await _mechanics.CreateAsync(mechanic);
        return Ok(created);
    }
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _mechanics.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var mechanic = await _mechanics.GetByIdAsync(id);
        return mechanic == null ? NotFound() : Ok(mechanic);
    }


    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _mechanics.DeleteAsync(id);
        return deleted ? Ok("Майстра видалено") : NotFound();
    }
}
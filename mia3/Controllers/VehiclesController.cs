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
public class VehiclesController : ControllerBase
{
    private readonly IVehicleRepository _vehicles;
    private readonly IMapper _mapper;

    public VehiclesController(IVehicleRepository vehicles, IMapper mapper)
    {
        _vehicles = vehicles;
        _mapper = mapper;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateVehicleDto dto)
    {
        var vehicle = _mapper.Map<Vehicle>(dto);
        var created = await _vehicles.CreateAsync(vehicle);
        return Ok(created);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _vehicles.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var vehicle = await _vehicles.GetByIdAsync(id);
        return vehicle == null ? NotFound() : Ok(vehicle);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _vehicles.DeleteAsync(id);
        return deleted ? Ok("Автомобіль видалено") : NotFound();
    }
}
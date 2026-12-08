using AutoMapper;
using mia3.DTOs;
using mia3.Models;
using mia3.Repositories;
using mia3.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace mia3.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IAutoServiceManager _service;
    private readonly IRepairOrderRepository _orders;
    private readonly IMapper _mapper;

    public OrdersController(IAutoServiceManager service, IRepairOrderRepository orders, IMapper mapper)
    {
        _service = service;
        _orders = orders;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _orders.GetAllAsync();
        var dtos = _mapper.Map<List<RepairOrderResponseDto>>(orders);
        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(string id)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order == null) return NotFound();

        return Ok(_mapper.Map<RepairOrderResponseDto>(order));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteOrder(string id)
    {
        var deleted = await _orders.DeleteAsync(id);
        return deleted ? Ok("Видалено") : NotFound();
    }

    [HttpPost("receive-vehicle")]
    public async Task<IActionResult> ReceiveVehicle(string vehicleId, int currentMileage, string complaints, Specialization requiredSpec)
    {
        try
        {
            var order = await _service.ReceiveVehicleAsync(vehicleId, currentMileage, complaints, requiredSpec);
            var dto = _mapper.Map<RepairOrderResponseDto>(order);
            return Ok(new { Message = "Наряд створено, графік майстра зарезервовано", Order = dto });
        }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
    }

    [HttpPost("{orderId}/approve-estimate")]
    public async Task<IActionResult> ApproveEstimate(string orderId, int hours, decimal partsCost, decimal advancePayment, bool clientConfirmed, [FromBody] List<string> parts)
    {
        try
        {
            var order = await _service.ApproveEstimateAsync(orderId, hours, partsCost, advancePayment, clientConfirmed, parts);
            var dto = _mapper.Map<RepairOrderResponseDto>(order);
            return Ok(new { Message = "Кошторис затверджено, запчастини заброньовано", Order = dto });
        }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
    }

    [HttpPost("{orderId}/complete")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CompleteOrder(string orderId, bool qualityControlPassed)
    {
        try
        {
            var order = await _service.CompleteOrderAsync(orderId, qualityControlPassed);
            var dto = _mapper.Map<RepairOrderResponseDto>(order);
            return Ok(new { Message = "Авто видано (Released), гарантія відкрита", Order = dto });
        }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
    }
}
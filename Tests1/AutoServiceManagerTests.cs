using mia3.Models;
using mia3.Repositories;
using mia3.Services;
using Moq;
using Xunit;
using static mia3.Services.IAutoServiceManager;

namespace mia3.Tests;

public class AutoServiceManagerTests
{
    private readonly Mock<IVehicleRepository> _vehicleRepo;
    private readonly Mock<IMechanicRepository> _mechanicRepo;
    private readonly Mock<IRepairOrderRepository> _orderRepo;
    private readonly AutoServiceManager _service;

    public AutoServiceManagerTests()
    {
        _vehicleRepo = new Mock<IVehicleRepository>();
        _mechanicRepo = new Mock<IMechanicRepository>();
        _orderRepo = new Mock<IRepairOrderRepository>();

        _service = new AutoServiceManager(
            _vehicleRepo.Object,
            _mechanicRepo.Object,
            _orderRepo.Object
        );
    }

    // 1. Успішний прийом авто на діагностику
    [Fact]
    public async Task ReceiveVehicleAsync_ValidData_CreatesOrderInDiagnostics()
    {
        var car = new Vehicle
        {
            Id = "1",
            VinCode = "1HGCM82633A004352",
            LicensePlate = "BX1234AA",
            Mileage = 50000
        };
        var mechanic = new Mechanic { Id = "10", Specialization = Specialization.Engine, IsActive = true };

        _vehicleRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(car);
        _mechanicRepo.Setup(r => r.FindAvailableAsync(Specialization.Engine)).ReturnsAsync(mechanic);
        _orderRepo.Setup(r => r.CreateAsync(It.IsAny<RepairOrder>()))
                  .ReturnsAsync((RepairOrder order) => order);

        var result = await _service.ReceiveVehicleAsync("1", 50200, "Стук у двигуні", Specialization.Engine);

        Assert.NotNull(result);
        Assert.Equal(OrderStatus.Diagnostics, result.Status);
        Assert.Equal(50200, car.Mileage);
        _orderRepo.Verify(r => r.CreateAsync(It.IsAny<RepairOrder>()), Times.Once);
    }

    // 2. Граничний випадок: новий пробіг менший за поточний
    [Fact]
    public async Task ReceiveVehicleAsync_LowerMileage_ThrowsInvalidOperationException()
    {
        var car = new Vehicle { Id = "1", Mileage = 80000 };
        _vehicleRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(car);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.ReceiveVehicleAsync("1", 75000, "Шум у підвісці", Specialization.Chassis));

        _orderRepo.Verify(r => r.CreateAsync(It.IsAny<RepairOrder>()), Times.Never);
    }

    // 3. Розрахунок кошторису зі знижкою 10% для постійного клієнта
    [Fact]
    public async Task ApproveEstimateAsync_RegularClient_Applies10PercentDiscount()
    {
        var order = new RepairOrder { Id = "100", VehicleId = "1", MechanicId = "10" };
        var car = new Vehicle { Id = "1", SuccessfulRepairsCount = 3 };
        var mechanic = new Mechanic { Id = "10", HourlyRate = 500 };

        _orderRepo.Setup(r => r.GetByIdAsync("100")).ReturnsAsync(order);
        _vehicleRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(car);
        _mechanicRepo.Setup(r => r.GetByIdAsync("10")).ReturnsAsync(mechanic);

        var result = await _service.ApproveEstimateAsync("100", 2, 600, 0, true, new List<string> { "Фільтр" });

        Assert.Equal(1500, result.TotalCost);
        Assert.Equal(OrderStatus.InProgress, result.Status);
        _orderRepo.Verify(r => r.UpdateAsync("100", order), Times.Once);
    }

    // 4. LINQ-агрегація: розрахунок виручки, середнього чеку та максимуму
    [Fact]
    public async Task GetCompletedOrdersStatisticsAsync_ValidOrders_CalculatesCorrectMetrics()
    {
        var orders = new List<RepairOrder>
        {
            new RepairOrder { Status = OrderStatus.Completed, TotalCost = 1000m },
            new RepairOrder { Status = OrderStatus.Completed, TotalCost = 3000m },
            new RepairOrder { Status = OrderStatus.Diagnostics, TotalCost = 5000m } // не враховується
        };
        _orderRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(orders);

        var stats = await _service.GetCompletedOrdersStatisticsAsync(0);

        Assert.Equal(2, stats.Count);
        Assert.Equal(4000m, stats.TotalRevenue);
        Assert.Equal(2000m, stats.AverageCheck);
        Assert.Equal(3000m, stats.MaxOrderCost);

        _orderRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    // 5. Граничний випадок: порожня колекція замовлень з бази даних
    [Fact]
    public async Task GetCompletedOrdersStatisticsAsync_EmptyOrdersList_ReturnsZeros()
    {
        _orderRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<RepairOrder>());

        var stats = await _service.GetCompletedOrdersStatisticsAsync(0);

        Assert.Equal(0, stats.Count);
        Assert.Equal(0m, stats.TotalRevenue);
        Assert.Equal(0m, stats.AverageCheck);
        Assert.Equal(0m, stats.MaxOrderCost);
    }

    // 6. Валідація вхідних даних: від'ємна сума фільтра
    [Fact]
    public async Task GetCompletedOrdersStatisticsAsync_NegativeMinCost_ThrowsArgumentOutOfRangeException()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _service.GetCompletedOrdersStatisticsAsync(-100));

        _orderRepo.Verify(r => r.GetAllAsync(), Times.Never);
    }

    // 7. Відсутність сутності в БД при закритті замовлення
    [Fact]
    public async Task CompleteOrderAsync_OrderNotFound_ThrowsKeyNotFoundException()
    {
        _orderRepo.Setup(r => r.GetByIdAsync("999")).ReturnsAsync((RepairOrder?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.CompleteOrderAsync("999", true));
    }
}
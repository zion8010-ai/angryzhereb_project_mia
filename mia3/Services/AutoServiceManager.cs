using mia3.Models;
using mia3.Repositories;

namespace mia3.Services;

public interface IAutoServiceManager
{
    Task<RepairOrder> ReceiveVehicleAsync(string vehicleId, int currentMileage, string complaints, Specialization requiredSpec);
    Task<RepairOrder> ApproveEstimateAsync(string orderId, int hours, decimal partsCost, decimal advancePayment, bool clientConfirmed, List<string> parts);
    Task<RepairOrder> CompleteOrderAsync(string orderId, bool qualityControlPassed);
    Task<(int Count, decimal TotalRevenue, decimal AverageCheck, decimal MaxOrderCost)> GetCompletedOrdersStatisticsAsync(decimal minOrderCost = 0);
}

public class AutoServiceManager : IAutoServiceManager
{
    private readonly IVehicleRepository _vehicles;
    private readonly IMechanicRepository _mechanics;
    private readonly IRepairOrderRepository _orders;

    public AutoServiceManager(
        IVehicleRepository vehicles,
        IMechanicRepository mechanics,
        IRepairOrderRepository orders)
    {
        _vehicles = vehicles;
        _mechanics = mechanics;
        _orders = orders;
    }

    // БІЗНЕС-ЗАДАЧА 1: Прийом авто та формування наряду-замовлення
    public async Task<RepairOrder> ReceiveVehicleAsync(string vehicleId, int currentMileage, string complaints, Specialization requiredSpec)
    {
        var vehicle = await _vehicles.GetByIdAsync(vehicleId)
            ?? throw new KeyNotFoundException("Автомобіль не знайдено.");

        if (string.IsNullOrWhiteSpace(vehicle.VinCode) || string.IsNullOrWhiteSpace(vehicle.LicensePlate))
            throw new InvalidOperationException("Відсутній коректний VIN-код або держномер.");

        if (currentMileage < vehicle.Mileage)
            throw new InvalidOperationException($"Поточний пробіг ({currentMileage}) не може бути меншим за попередній ({vehicle.Mileage}).");

        var mechanic = await _mechanics.FindAvailableAsync(requiredSpec)
            ?? throw new InvalidOperationException("Немає активного майстра потрібної спеціалізації.");

        // Оновлюємо пробіг авто та резервуємо графік майстра
        vehicle.Mileage = currentMileage;
        vehicle.Status = "InService";
        await _vehicles.UpdateAsync(vehicle.Id, vehicle);

        mechanic.IsScheduleReserved = true;
        await _mechanics.UpdateAsync(mechanic.Id, mechanic);

        var order = new RepairOrder
        {
            VehicleId = vehicle.Id,
            MechanicId = mechanic.Id,
            RecordedMileage = currentMileage,
            ClientComplaints = complaints,
            Status = OrderStatus.Diagnostics
        };

        return await _orders.CreateAsync(order);
    }

    // БІЗНЕС-ЗАДАЧА 2: Затвердження кошторису та резервування автозапчастин
    public async Task<RepairOrder> ApproveEstimateAsync(string orderId, int hours, decimal partsCost, decimal advancePayment, bool clientConfirmed, List<string> parts)
    {
        var order = await _orders.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException("Наряд-замовлення не знайдено.");

        if (order.Status != OrderStatus.Diagnostics)
            throw new InvalidOperationException("Затвердження кошторису можливе лише на етапі діагностики.");

        if (!clientConfirmed)
            throw new InvalidOperationException("Не отримано електронне підтвердження бюджету від клієнта.");

        var mechanic = await _mechanics.GetByIdAsync(order.MechanicId!)
            ?? throw new KeyNotFoundException("Закріпленого майстра не знайдено.");

        var vehicle = await _vehicles.GetByIdAsync(order.VehicleId)
            ?? throw new KeyNotFoundException("Автомобіль не знайдено.");

        // 10% дисконт на вартість виконаних робіт для постійних клієнтів (від 3 ремонтів)
        decimal workCost = hours * mechanic.HourlyRate;
        if (vehicle.SuccessfulRepairsCount >= 3)
            workCost *= 0.9m;

        order.EstimatedHours = hours;
        order.PartsCost = partsCost;
        order.TotalCost = workCost + partsCost;
        order.AdvancePayment = advancePayment;
        order.IsClientApproved = true;
        order.ReservedParts = parts;
        order.Status = OrderStatus.InProgress;

        await _orders.UpdateAsync(order.Id, order);
        return order;
    }

    // БІЗНЕС-ЗАДАЧА 3: Контроль якості, видача авто та відкриття гарантії
    public async Task<RepairOrder> CompleteOrderAsync(string orderId, bool qualityControlPassed)
    {
        var order = await _orders.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException("Наряд-замовлення не знайдено.");

        if (order.Status != OrderStatus.ReadyForPickup)
            throw new InvalidOperationException("Закрити наряд дозволено лише зі статусу ReadyForPickup.");

        if (!qualityControlPassed)
            throw new InvalidOperationException("Авто не пройшло контроль якості майстра зміни.");

        var vehicle = await _vehicles.GetByIdAsync(order.VehicleId)
            ?? throw new KeyNotFoundException("Автомобіль не знайдено.");

        // Повна оплата з вирахуванням авансу
        order.FinalPaidAmount = Math.Max(0, order.TotalCost - order.AdvancePayment);
        order.QualityControlPassed = true;
        order.Status = OrderStatus.Completed;
        order.WarrantyEndDate = DateTime.UtcNow.AddMonths(6);
        order.WarrantyEndMileage = vehicle.Mileage + 10000;

        vehicle.Status = "Released";
        vehicle.SuccessfulRepairsCount++;

        await _orders.UpdateAsync(order.Id, order);
        await _vehicles.UpdateAsync(vehicle.Id, vehicle);

        if (!string.IsNullOrEmpty(order.MechanicId))
        {
            var mechanic = await _mechanics.GetByIdAsync(order.MechanicId);
            if (mechanic != null)
            {
                mechanic.IsScheduleReserved = false;
                await _mechanics.UpdateAsync(mechanic.Id, mechanic);
            }
        }

        return order;
    }

    // БІЗНЕС-ЗАДАЧА 4 (LINQ-агрегація): Статистика завершених замовлень
    public async Task<(int Count, decimal TotalRevenue, decimal AverageCheck, decimal MaxOrderCost)> GetCompletedOrdersStatisticsAsync(decimal minOrderCost = 0)
    {
        if (minOrderCost < 0)
            throw new ArgumentOutOfRangeException(nameof(minOrderCost), "Мінімальна сума не може бути від'ємною.");

        var allOrders = await _orders.GetAllAsync();

        var completedOrders = allOrders
            .Where(o => o.Status == OrderStatus.Completed && o.TotalCost >= minOrderCost)
            .ToList();

        if (!completedOrders.Any())
            return (0, 0m, 0m, 0m);

        int count = completedOrders.Count;
        decimal totalRevenue = completedOrders.Sum(o => o.TotalCost);
        decimal averageCheck = completedOrders.Average(o => o.TotalCost);
        decimal maxOrderCost = completedOrders.Max(o => o.TotalCost);

        return (count, totalRevenue, averageCheck, maxOrderCost);
    }
}
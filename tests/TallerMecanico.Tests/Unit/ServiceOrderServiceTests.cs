using TallerMecanico.Domain.Abstractions;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.Settings;
using TallerMecanico.Domain.Validation;
using TallerMecanico.Domain.ValueObjects;
using TallerMecanico.Services.Business;
using TallerMecanico.Services.Settings;
using static TallerMecanico.Tests.TestData;

namespace TallerMecanico.Tests.Unit;

/// <summary>
/// Pruebas unitarias de <see cref="ServiceOrderService"/> usando repositorios falsos en memoria
/// (demuestra que la lógica de negocio no depende de SQL Server gracias a las interfaces).
/// </summary>
public class ServiceOrderServiceTests
{
    private readonly FakeOrderRepository _orders = new();
    private readonly ServiceOrderService _service;

    public ServiceOrderServiceTests()
    {
        _service = new ServiceOrderService(_orders, new FakeTechnicianRepository(), new FakeSettings(), () => At(8));
    }

    private static ServiceOrder NewOrder(int startHour, int endHour, ServiceType type = ServiceType.Standard)
    {
        ServiceOrder order = new()
        {
            CustomerId = 1,
            VehicleId = 1,
            TechnicianId = 1,
            ScheduledStart = At(startHour),
            ScheduledEnd = At(endHour),
            Diagnosis = "Ruido en suspensión",
            ServiceType = type
        };
        order.AddLine(Labor(1000));
        return order;
    }

    [Fact]
    public async Task SaveAsync_FreeSlot_PersistsWithCalculatedTotalsAndRaisesEvent()
    {
        ServiceOrder? notified = null;
        _service.OrderSaved += (_, e) => notified = e.Order;
        ServiceOrder order = NewOrder(10, 11);

        await _service.SaveAsync(order);

        Assert.Equal(1160m, order.Total);
        Assert.Single(_orders.Saved);
        Assert.Same(order, notified);
    }

    [Fact]
    public async Task SaveAsync_OverlappingSlot_ThrowsScheduleConflict()
    {
        _orders.Slots.Add(new ScheduledSlot(1500, new TimeSlot(At(10), At(12))));

        BusinessValidationException ex = await Assert.ThrowsAsync<BusinessValidationException>(
            () => _service.SaveAsync(NewOrder(11, 13)));

        ValidationError error = Assert.Single(ex.Result.Errors);
        Assert.Equal("Schedule_Conflict", error.MessageKey);
        Assert.Equal(1500, error.Args[0]);
        Assert.Empty(_orders.Saved);
    }

    [Fact]
    public async Task ValidateAsync_ReschedulingSameOrder_IgnoresItsOwnSlot()
    {
        ServiceOrder order = NewOrder(10, 11);
        order.Id = 1500;
        _orders.Slots.Add(new ScheduledSlot(1500, new TimeSlot(At(10), At(11))));

        ValidationResult result = await _service.ValidateAsync(order);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_MissingDataAndLines_ReportsAllFields()
    {
        ValidationResult result = await _service.ValidateAsync(new ServiceOrder { ScheduledStart = At(10), ScheduledEnd = At(11) });

        Assert.Equal(
            ["CustomerId", "VehicleId", "TechnicianId", "Diagnosis", "Lines"],
            result.Errors.Select(e => e.Field));
    }

    // ---------------- Dobles de prueba ----------------

    private sealed class FakeSettings : ISettingsService
    {
        public AppSettings Current { get; } = Settings();

        public event EventHandler<SettingsChangedEventArgs>? SettingsChanged { add { } remove { } }

        public void Save(AppSettings settings) => throw new NotSupportedException();
    }

    private sealed class FakeTechnicianRepository : ITechnicianRepository
    {
        public Task<IReadOnlyList<Technician>> GetActiveAsync() =>
            Task.FromResult<IReadOnlyList<Technician>>([new Technician { Id = 1, FullName = "Técnico" }]);
    }

    private sealed class FakeOrderRepository : IServiceOrderRepository
    {
        public List<ScheduledSlot> Slots { get; } = [];

        public List<ServiceOrder> Saved { get; } = [];

        public Task<IReadOnlyList<ScheduledSlot>> GetTechnicianSlotsAsync(int technicianId, DateOnly day, int excludeOrderId) =>
            Task.FromResult<IReadOnlyList<ScheduledSlot>>(Slots.Where(s => s.ServiceOrderId != excludeOrderId).ToList());

        public Task<int> InsertAsync(ServiceOrder order)
        {
            order.Id = 2000 + Saved.Count;
            Saved.Add(order);
            return Task.FromResult(order.Id);
        }

        public Task UpdateAsync(ServiceOrder order)
        {
            Saved.Add(order);
            return Task.CompletedTask;
        }

        public Task<ServiceOrder?> GetByIdAsync(int id) => Task.FromResult(Saved.Find(o => o.Id == id));

        public Task<IReadOnlyList<ServiceOrder>> GetByScheduleRangeAsync(DateTime from, DateTime to, params OrderStatus[] statuses) =>
            Task.FromResult<IReadOnlyList<ServiceOrder>>([]);

        public Task<IReadOnlyList<ServiceOrder>> GetOpenAsync() => Task.FromResult<IReadOnlyList<ServiceOrder>>([]);

        public Task<IReadOnlyList<ServiceOrder>> GetClosedAsync(DateTime from, DateTime to) =>
            Task.FromResult<IReadOnlyList<ServiceOrder>>([]);
    }
}

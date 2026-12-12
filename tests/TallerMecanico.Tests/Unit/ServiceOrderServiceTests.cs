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
    /// <summary>Repositorio falso de órdenes, en memoria.</summary>
    private readonly FakeOrderRepository _orders = new();
    /// <summary>Servicio que se prueba.</summary>
    private readonly ServiceOrderService _service;

    /// <summary>Crea el servicio con repositorios falsos y un reloj fijo a las 8:00.</summary>
    public ServiceOrderServiceTests()
    {
        _service = new ServiceOrderService(_orders, new FakeTechnicianRepository(), new FakeSettings(), () => At(8));
    }

    /// <summary>Crea una orden de prueba con el horario y el tipo de servicio indicados.</summary>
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

    /// <summary>En un horario libre, la orden se guarda con sus totales calculados y dispara OrderSaved.</summary>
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

    /// <summary>En un horario ocupado, guardar lanza una excepción con el conflicto.</summary>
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

    /// <summary>Al reprogramar una orden no choca contra su propio horario.</summary>
    [Fact]
    public async Task ValidateAsync_ReschedulingSameOrder_IgnoresItsOwnSlot()
    {
        ServiceOrder order = NewOrder(10, 11);
        order.Id = 1500;
        _orders.Slots.Add(new ScheduledSlot(1500, new TimeSlot(At(10), At(11))));

        ValidationResult result = await _service.ValidateAsync(order);

        Assert.True(result.IsValid);
    }

    /// <summary>Si faltan datos y renglones se reportan todos los campos a la vez.</summary>
    [Fact]
    public async Task ValidateAsync_MissingDataAndLines_ReportsAllFields()
    {
        ValidationResult result = await _service.ValidateAsync(new ServiceOrder { ScheduledStart = At(10), ScheduledEnd = At(11) });

        Assert.Equal(
            ["CustomerId", "VehicleId", "TechnicianId", "Diagnosis", "Lines"],
            result.Errors.Select(e => e.Field));
    }

    // ---------------- Dobles de prueba ----------------

    /// <summary>Configuración falsa con los valores de <see cref="TestData.Settings"/>.</summary>
    private sealed class FakeSettings : ISettingsService
    {
        /// <summary>Configuración vigente.</summary>
        public AppSettings Current { get; } = Settings();

        /// <summary>No se usa en estas pruebas.</summary>
        public event EventHandler<SettingsChangedEventArgs>? SettingsChanged { add { } remove { } }

        /// <summary>No se usa en estas pruebas.</summary>
        public void Save(AppSettings settings) => throw new NotSupportedException();
    }

    /// <summary>Repositorio falso de técnicos.</summary>
    private sealed class FakeTechnicianRepository : ITechnicianRepository
    {
        /// <summary>Devuelve un solo técnico activo.</summary>
        public Task<IReadOnlyList<Technician>> GetActiveAsync() =>
            Task.FromResult<IReadOnlyList<Technician>>([new Technician { Id = 1, FullName = "Técnico" }]);
    }

    /// <summary>Repositorio falso de órdenes que guarda en listas en memoria.</summary>
    private sealed class FakeOrderRepository : IServiceOrderRepository
    {
        /// <summary>Citas ya agendadas que devuelve la consulta de agenda.</summary>
        public List<ScheduledSlot> Slots { get; } = [];

        /// <summary>Órdenes que guardó el servicio.</summary>
        public List<ServiceOrder> Saved { get; } = [];

        /// <summary>Devuelve las citas agendadas, sin la orden excluida.</summary>
        public Task<IReadOnlyList<ScheduledSlot>> GetTechnicianSlotsAsync(int technicianId, DateOnly day, int excludeOrderId) =>
            Task.FromResult<IReadOnlyList<ScheduledSlot>>(Slots.Where(s => s.ServiceOrderId != excludeOrderId).ToList());

        /// <summary>Guarda la orden en memoria y le asigna un id.</summary>
        public Task<int> InsertAsync(ServiceOrder order)
        {
            order.Id = 2000 + Saved.Count;
            Saved.Add(order);
            return Task.FromResult(order.Id);
        }

        /// <summary>Registra la orden actualizada.</summary>
        public Task UpdateAsync(ServiceOrder order)
        {
            Saved.Add(order);
            return Task.CompletedTask;
        }

        /// <summary>Busca una orden guardada por su id.</summary>
        public Task<ServiceOrder?> GetByIdAsync(int id) => Task.FromResult(Saved.Find(o => o.Id == id));

        /// <summary>No se usa: devuelve una lista vacía.</summary>
        public Task<IReadOnlyList<ServiceOrder>> GetByScheduleRangeAsync(DateTime from, DateTime to, params OrderStatus[] statuses) =>
            Task.FromResult<IReadOnlyList<ServiceOrder>>([]);

        /// <summary>No se usa: devuelve una lista vacía.</summary>
        public Task<IReadOnlyList<ServiceOrder>> GetOpenAsync() => Task.FromResult<IReadOnlyList<ServiceOrder>>([]);

        /// <summary>No se usa: devuelve una lista vacía.</summary>
        public Task<IReadOnlyList<ServiceOrder>> GetClosedAsync(DateTime from, DateTime to) =>
            Task.FromResult<IReadOnlyList<ServiceOrder>>([]);
    }
}

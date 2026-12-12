using TallerMecanico.Domain.Abstractions;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.Validation;
using TallerMecanico.Domain.ValueObjects;
using TallerMecanico.Services.Pricing;
using TallerMecanico.Services.Scheduling;
using TallerMecanico.Services.Settings;

namespace TallerMecanico.Services.Business;

/// <summary>
/// Datos del evento que se dispara cuando una orden se guarda o cambia de estatus.
/// </summary>
/// <param name="order">Orden afectada.</param>
public sealed class ServiceOrderEventArgs(ServiceOrder order) : EventArgs
{
    /// <summary>Orden afectada.</summary>
    public ServiceOrder Order { get; } = order;
}

/// <summary>
/// Lógica de negocio de las órdenes de servicio: cálculo de costos, validación de agenda y persistencia.
/// </summary>
public sealed class ServiceOrderService
{
    /// <summary>Repositorio de órdenes de servicio.</summary>
    private readonly IServiceOrderRepository _orderRepository;
    /// <summary>Repositorio de técnicos.</summary>
    private readonly ITechnicianRepository _technicianRepository;
    /// <summary>Configuración vigente: horario, impuesto y reglas de cálculo.</summary>
    private readonly ISettingsService _settingsService;
    /// <summary>Reloj inyectable que da la fecha y hora actual; las pruebas usan una fecha fija.</summary>
    private readonly Func<DateTime> _clock;

    /// <summary>
    /// Crea el servicio.
    /// </summary>
    /// <param name="orderRepository">Repositorio de órdenes.</param>
    /// <param name="technicianRepository">Repositorio de técnicos.</param>
    /// <param name="settingsService">Configuración vigente.</param>
    /// <param name="clock">Reloj inyectable para pruebas; por defecto <see cref="DateTime.Now"/>.</param>
    public ServiceOrderService(
        IServiceOrderRepository orderRepository,
        ITechnicianRepository technicianRepository,
        ISettingsService settingsService,
        Func<DateTime>? clock = null)
    {
        _orderRepository = orderRepository;
        _technicianRepository = technicianRepository;
        _settingsService = settingsService;
        _clock = clock ?? (() => DateTime.Now);
    }

    /// <summary>
    /// Evento propio: se dispara después de guardar una orden o cambiar su estatus,
    /// para que el tablero se actualice sin consultar continuamente la base de datos.
    /// </summary>
    public event EventHandler<ServiceOrderEventArgs>? OrderSaved;

    /// <summary>Técnicos activos.</summary>
    /// <returns>Lista de técnicos.</returns>
    public Task<IReadOnlyList<Technician>> GetTechniciansAsync() => _technicianRepository.GetActiveAsync();

    /// <summary>Orden completa con renglones.</summary>
    /// <param name="id">Identificador.</param>
    /// <returns>La orden o <c>null</c>.</returns>
    public Task<ServiceOrder?> GetByIdAsync(int id) => _orderRepository.GetByIdAsync(id);

    /// <summary>Órdenes abiertas para el tablero.</summary>
    /// <returns>Órdenes Pendientes y En proceso.</returns>
    public Task<IReadOnlyList<ServiceOrder>> GetOpenAsync() => _orderRepository.GetOpenAsync();

    /// <summary>Órdenes programadas en un día (todas las de estatus).</summary>
    /// <param name="day">Día.</param>
    /// <returns>Órdenes del día.</returns>
    public Task<IReadOnlyList<ServiceOrder>> GetByDayAsync(DateTime day) =>
        _orderRepository.GetByScheduleRangeAsync(day.Date, day.Date.AddDays(1));

    /// <summary>
    /// Calcula el costo con la estrategia correspondiente al tipo de servicio.
    /// </summary>
    /// <param name="order">Orden.</param>
    /// <returns>Desglose del costo.</returns>
    public CostBreakdown CalculateCost(ServiceOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        PricingContext context = new(order.Lines, order.CustomerIsMember, order.Slot, _settingsService.Current);
        return ServicePricingFactory.Create(order.ServiceType).Calculate(context);
    }

    /// <summary>
    /// Verifica que el técnico esté libre en el horario de la orden (consulta SQL Server).
    /// </summary>
    /// <param name="order">Orden a agendar o reprogramar.</param>
    /// <returns>La cita en conflicto o <c>null</c> si está libre.</returns>
    public async Task<ScheduledSlot?> FindScheduleConflictAsync(ServiceOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (!order.Slot.IsValid || order.TechnicianId <= 0)
        {
            return null;
        }

        // Una cita puede cruzar la medianoche: se consultan todos los días que toca.
        List<ScheduledSlot> booked = [];
        for (DateOnly day = DateOnly.FromDateTime(order.ScheduledStart);
             day <= DateOnly.FromDateTime(order.ScheduledEnd.AddTicks(-1));
             day = day.AddDays(1))
        {
            booked.AddRange(await _orderRepository.GetTechnicianSlotsAsync(order.TechnicianId, day, order.Id));
        }

        return ScheduleValidator.FindConflict(order.Slot, booked.DistinctBy(s => s.ServiceOrderId));
    }

    /// <summary>
    /// Valida todos los datos de la orden, incluida la disponibilidad del técnico.
    /// </summary>
    /// <param name="order">Orden.</param>
    /// <returns>Errores encontrados.</returns>
    public async Task<ValidationResult> ValidateAsync(ServiceOrder order)
    {
        ValidationResult result = ValidateFields(order);
        if (!order.IsOpen)
        {
            return result; // Una orden cerrada ya no ocupa ni valida agenda.
        }

        foreach (ValidationError error in ScheduleValidator
                     .ValidateBusinessRules(order.Slot, order.ServiceType, _settingsService.Current, order.IsNew, _clock())
                     .Errors)
        {
            result.Add(error.Field, error.MessageKey, error.Args);
        }

        if (result.IsValid)
        {
            ScheduledSlot? conflict = await FindScheduleConflictAsync(order);
            if (conflict is not null)
            {
                result.Add(nameof(ServiceOrder.ScheduledStart), "Schedule_Conflict",
                    conflict.ServiceOrderId, conflict.Slot.Start, conflict.Slot.End);
            }
        }

        return result;
    }

    /// <summary>
    /// Validaciones de captura que no dependen de la agenda.
    /// </summary>
    /// <param name="order">Orden.</param>
    /// <returns>Errores encontrados.</returns>
    public static ValidationResult ValidateFields(ServiceOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return new ValidationResult()
            .AddIf(order.CustomerId <= 0, nameof(ServiceOrder.CustomerId), "Val_Required")
            .AddIf(order.VehicleId <= 0, nameof(ServiceOrder.VehicleId), "Val_Required")
            .AddIf(order.TechnicianId <= 0, nameof(ServiceOrder.TechnicianId), "Val_Required")
            .AddIf(order.Diagnosis.Trim().Length < 5, nameof(ServiceOrder.Diagnosis), "Val_Diagnosis")
            .AddIf(order.Diagnosis.Length > 1000, nameof(ServiceOrder.Diagnosis), "Val_MaxLength", 1000)
            .AddIf(order.Lines.Count == 0, nameof(ServiceOrder.Lines), "Val_NoLines");
    }

    /// <summary>
    /// Valida, recalcula importes y guarda la orden (encabezado + renglones en una transacción).
    /// </summary>
    /// <param name="order">Orden.</param>
    /// <returns>Tarea asíncrona.</returns>
    /// <exception cref="BusinessValidationException">Si hay errores de validación o traslape de agenda.</exception>
    public async Task SaveAsync(ServiceOrder order)
    {
        ValidationResult result = await ValidateAsync(order);
        if (!result.IsValid)
        {
            throw new BusinessValidationException(result);
        }

        // Los importes siempre se recalculan en el servidor de negocio: nunca se confía en los de la UI.
        order.ApplyCost(CalculateCost(order));

        if (order.IsNew)
        {
            order.CreatedAt = _clock();
            await _orderRepository.InsertAsync(order);
        }
        else
        {
            await _orderRepository.UpdateAsync(order);
        }

        OnOrderSaved(new ServiceOrderEventArgs(order));
    }

    /// <summary>
    /// Cambia el estatus de una orden existente y lo persiste.
    /// </summary>
    /// <param name="orderId">Orden.</param>
    /// <param name="newStatus">Nuevo estatus.</param>
    /// <returns>La orden actualizada.</returns>
    /// <exception cref="BusinessValidationException">Si la transición no está permitida.</exception>
    public async Task<ServiceOrder> ChangeStatusAsync(int orderId, OrderStatus newStatus)
    {
        ServiceOrder order = await _orderRepository.GetByIdAsync(orderId)
            ?? throw new BusinessValidationException(new ValidationResult().Add("Id", "Val_OrderNotFound", orderId));

        if (!order.CanChangeStatusTo(newStatus))
        {
            throw new BusinessValidationException(
                new ValidationResult().Add(nameof(ServiceOrder.Status), "Val_StatusTransition", order.Status, newStatus));
        }

        order.ChangeStatus(newStatus, _clock());
        await _orderRepository.UpdateAsync(order);
        OnOrderSaved(new ServiceOrderEventArgs(order));
        return order;
    }

    /// <summary>
    /// Clasifica la urgencia visual de una orden para el tablero.
    /// </summary>
    /// <param name="order">Orden.</param>
    /// <param name="now">Fecha/hora actual.</param>
    /// <returns>Nivel de urgencia.</returns>
    public static OrderUrgency GetUrgency(ServiceOrder order, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(order);
        return order.Status switch
        {
            OrderStatus.Completed => OrderUrgency.Done,
            OrderStatus.Cancelled => OrderUrgency.Cancelled,
            OrderStatus.Pending when order.ScheduledStart < now => OrderUrgency.Overdue,
            OrderStatus.InProgress when order.ScheduledEnd < now => OrderUrgency.Overdue,
            _ when order.ServiceType == ServiceType.Express => OrderUrgency.Express,
            OrderStatus.InProgress => OrderUrgency.InProgress,
            _ when order.ScheduledStart < now.AddHours(1) => OrderUrgency.Soon,
            _ => OrderUrgency.Normal
        };
    }

    /// <summary>Dispara el evento <see cref="OrderSaved"/>.</summary>
    /// <param name="e">Datos del evento.</param>
    private void OnOrderSaved(ServiceOrderEventArgs e) => OrderSaved?.Invoke(this, e);
}

/// <summary>
/// Nivel de urgencia visual de una orden en el tablero (define su color).
/// </summary>
public enum OrderUrgency
{
    /// <summary>Programada sin urgencia.</summary>
    Normal,

    /// <summary>Inicia en menos de una hora.</summary>
    Soon,

    /// <summary>En proceso dentro de su horario.</summary>
    InProgress,

    /// <summary>Servicio express.</summary>
    Express,

    /// <summary>Retrasada: debió iniciar o terminar y no lo hizo.</summary>
    Overdue,

    /// <summary>Finalizada.</summary>
    Done,

    /// <summary>Cancelada.</summary>
    Cancelled
}

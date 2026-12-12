using TallerMecanico.Domain.Common;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.ValueObjects;

namespace TallerMecanico.Domain.Entities;

/// <summary>
/// Orden de servicio: vincula cliente, vehículo y técnico en un horario programado,
/// con su diagnóstico, renglones aplicados, importes calculados y estatus.
/// </summary>
public sealed class ServiceOrder : EntityBase
{
    /// <summary>
    /// Transiciones de estatus permitidas. Las órdenes Finalizadas y Canceladas son definitivas.
    /// </summary>
    private static readonly Dictionary<OrderStatus, OrderStatus[]> _allowedTransitions = new()
    {
        [OrderStatus.Pending] = [OrderStatus.InProgress, OrderStatus.Completed, OrderStatus.Cancelled],
        [OrderStatus.InProgress] = [OrderStatus.Pending, OrderStatus.Completed, OrderStatus.Cancelled],
        [OrderStatus.Completed] = [],
        [OrderStatus.Cancelled] = []
    };

    /// <summary>Renglones de la orden; solo cambian con <see cref="AddLine"/> y <see cref="RemoveLine"/>.</summary>
    private readonly List<ServiceOrderLine> _lines = [];

    /// <summary>Cliente que solicita el servicio.</summary>
    public int CustomerId { get; set; }

    /// <summary>Vehículo atendido (debe pertenecer al cliente).</summary>
    public int VehicleId { get; set; }

    /// <summary>Técnico asignado.</summary>
    public int TechnicianId { get; set; }

    /// <summary>Fecha y hora de inicio programada.</summary>
    public DateTime ScheduledStart { get; set; }

    /// <summary>Fecha y hora de fin programada.</summary>
    public DateTime ScheduledEnd { get; set; }

    /// <summary>Diagnóstico o descripción del problema reportado.</summary>
    public string Diagnosis { get; set; } = string.Empty;

    /// <summary>Tipo de servicio (determina la estrategia de cálculo).</summary>
    public ServiceType ServiceType { get; set; } = ServiceType.Standard;

    /// <summary>Estatus actual. Se modifica únicamente mediante <see cref="ChangeStatus"/>.</summary>
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;

    /// <summary>Suma de renglones.</summary>
    public decimal Subtotal { get; private set; }

    /// <summary>Descuentos aplicados.</summary>
    public decimal DiscountAmount { get; private set; }

    /// <summary>Recargos aplicados.</summary>
    public decimal SurchargeAmount { get; private set; }

    /// <summary>Impuestos.</summary>
    public decimal TaxAmount { get; private set; }

    /// <summary>Total a cobrar.</summary>
    public decimal Total { get; private set; }

    /// <summary>Fecha de creación de la orden.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>Fecha en la que la orden se finalizó o canceló.</summary>
    public DateTime? ClosedAt { get; private set; }

    // ----- Datos descriptivos obtenidos con JOIN (solo lectura para la UI) -----

    /// <summary>Nombre del cliente (dato de consulta).</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Indica si el cliente tiene membresía (dato de consulta, usado en el cálculo).</summary>
    public bool CustomerIsMember { get; set; }

    /// <summary>Descripción del vehículo (dato de consulta).</summary>
    public string VehicleDescription { get; set; } = string.Empty;

    /// <summary>Nombre del técnico (dato de consulta).</summary>
    public string TechnicianName { get; set; } = string.Empty;

    /// <summary>Renglones de la orden (colección de solo lectura; usar <see cref="AddLine"/>).</summary>
    public IReadOnlyList<ServiceOrderLine> Lines => _lines;

    /// <summary>Intervalo programado.</summary>
    public TimeSlot Slot => new(ScheduledStart, ScheduledEnd);

    /// <summary>La orden sigue abierta (Pendiente o En proceso).</summary>
    public bool IsOpen => Status is OrderStatus.Pending or OrderStatus.InProgress;

    /// <summary>
    /// Agrega un renglón. Si ya existe uno con el mismo elemento de catálogo y precio,
    /// suma la cantidad en lugar de duplicarlo.
    /// </summary>
    /// <param name="line">Renglón a agregar.</param>
    public void AddLine(ServiceOrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        ServiceOrderLine? existing = _lines.Find(l => l.CatalogItemId == line.CatalogItemId && l.UnitPrice == line.UnitPrice);
        if (existing is not null && line.CatalogItemId != 0)
        {
            existing.Quantity += line.Quantity;
            return;
        }

        line.ServiceOrderId = Id;
        _lines.Add(line);
    }

    /// <summary>
    /// Elimina un renglón de la orden.
    /// </summary>
    /// <param name="line">Renglón a eliminar.</param>
    /// <returns><c>true</c> si se eliminó.</returns>
    public bool RemoveLine(ServiceOrderLine line) => _lines.Remove(line);

    /// <summary>
    /// Elimina todos los renglones.
    /// </summary>
    public void ClearLines() => _lines.Clear();

    /// <summary>
    /// Copia los importes calculados por el motor de cálculo a la orden.
    /// </summary>
    /// <param name="cost">Desglose calculado.</param>
    public void ApplyCost(CostBreakdown cost)
    {
        ArgumentNullException.ThrowIfNull(cost);
        Subtotal = cost.Subtotal;
        DiscountAmount = cost.DiscountAmount;
        SurchargeAmount = cost.SurchargeAmount;
        TaxAmount = cost.TaxAmount;
        Total = cost.Total;
    }

    /// <summary>
    /// Indica si se permite cambiar del estatus actual al indicado.
    /// </summary>
    /// <param name="newStatus">Estatus destino.</param>
    /// <returns><c>true</c> si la transición es válida o es el mismo estatus.</returns>
    public bool CanChangeStatusTo(OrderStatus newStatus) =>
        newStatus == Status || _allowedTransitions[Status].Contains(newStatus);

    /// <summary>
    /// Cambia el estatus validando la transición y registrando la fecha de cierre.
    /// </summary>
    /// <param name="newStatus">Nuevo estatus.</param>
    /// <param name="now">Fecha/hora actual (inyectada para facilitar pruebas).</param>
    /// <exception cref="InvalidOperationException">Si la transición no está permitida.</exception>
    public void ChangeStatus(OrderStatus newStatus, DateTime now)
    {
        if (!CanChangeStatusTo(newStatus))
        {
            throw new InvalidOperationException($"Transition {Status} -> {newStatus} is not allowed.");
        }

        Status = newStatus;
        ClosedAt = newStatus is OrderStatus.Completed or OrderStatus.Cancelled ? now : null;
    }

    /// <summary>
    /// Restaura el estado persistido. Uso exclusivo de la capa de acceso a datos al hidratar la entidad.
    /// </summary>
    /// <param name="status">Estatus guardado.</param>
    /// <param name="closedAt">Fecha de cierre guardada.</param>
    /// <param name="cost">Importes guardados.</param>
    public void RestorePersistedState(OrderStatus status, DateTime? closedAt, CostBreakdown cost)
    {
        Status = status;
        ClosedAt = closedAt;
        ApplyCost(cost);
    }
}

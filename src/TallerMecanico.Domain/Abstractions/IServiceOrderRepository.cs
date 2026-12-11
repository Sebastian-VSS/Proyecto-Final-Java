using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.ValueObjects;

namespace TallerMecanico.Domain.Abstractions;

/// <summary>Contrato de acceso a datos de órdenes de servicio.</summary>
public interface IServiceOrderRepository
{
    /// <summary>Obtiene una orden con sus renglones.</summary>
    /// <param name="id">Identificador.</param>
    /// <returns>La orden o <c>null</c>.</returns>
    Task<ServiceOrder?> GetByIdAsync(int id);

    /// <summary>Órdenes cuyo inicio programado está en el rango, opcionalmente filtradas por estatus.</summary>
    /// <param name="from">Fecha inicial (incluida).</param>
    /// <param name="to">Fecha final (excluida).</param>
    /// <param name="statuses">Estatus a incluir; vacío = todos.</param>
    /// <returns>Órdenes sin renglones, ordenadas por inicio.</returns>
    Task<IReadOnlyList<ServiceOrder>> GetByScheduleRangeAsync(DateTime from, DateTime to, params OrderStatus[] statuses);

    /// <summary>Órdenes abiertas (Pendiente / En proceso) de cualquier fecha.</summary>
    /// <returns>Órdenes ordenadas por inicio.</returns>
    Task<IReadOnlyList<ServiceOrder>> GetOpenAsync();

    /// <summary>Órdenes finalizadas cuya fecha de cierre está en el rango.</summary>
    /// <param name="from">Fecha inicial (incluida).</param>
    /// <param name="to">Fecha final (excluida).</param>
    /// <returns>Órdenes finalizadas.</returns>
    Task<IReadOnlyList<ServiceOrder>> GetClosedAsync(DateTime from, DateTime to);

    /// <summary>
    /// Intervalos ocupados de un técnico en un día (excluye canceladas y, opcionalmente, una orden).
    /// </summary>
    /// <param name="technicianId">Técnico.</param>
    /// <param name="day">Día a consultar.</param>
    /// <param name="excludeOrderId">Orden a excluir (al reprogramar).</param>
    /// <returns>Citas del día.</returns>
    Task<IReadOnlyList<ScheduledSlot>> GetTechnicianSlotsAsync(int technicianId, DateOnly day, int excludeOrderId);

    /// <summary>Inserta encabezado y renglones en una transacción.</summary>
    /// <param name="order">Orden nueva.</param>
    /// <returns>Id generado.</returns>
    Task<int> InsertAsync(ServiceOrder order);

    /// <summary>Actualiza encabezado y reemplaza renglones en una transacción.</summary>
    /// <param name="order">Orden con cambios.</param>
    /// <returns>Tarea asíncrona.</returns>
    Task UpdateAsync(ServiceOrder order);
}

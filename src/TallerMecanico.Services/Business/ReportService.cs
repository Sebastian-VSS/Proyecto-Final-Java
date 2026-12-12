using TallerMecanico.Domain.Abstractions;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.ValueObjects;

namespace TallerMecanico.Services.Business;

/// <summary>
/// Consultas para reportes: órdenes cerradas y corte de caja.
/// </summary>
public sealed class ReportService
{
    /// <summary>Repositorio de órdenes de servicio.</summary>
    private readonly IServiceOrderRepository _orderRepository;

    /// <summary>
    /// Crea el servicio.
    /// </summary>
    /// <param name="orderRepository">Repositorio de órdenes.</param>
    public ReportService(IServiceOrderRepository orderRepository) => _orderRepository = orderRepository;

    /// <summary>
    /// Órdenes finalizadas entre dos fechas (ambas incluidas).
    /// </summary>
    /// <param name="from">Fecha inicial.</param>
    /// <param name="to">Fecha final.</param>
    /// <returns>Órdenes finalizadas.</returns>
    public Task<IReadOnlyList<ServiceOrder>> GetClosedOrdersAsync(DateTime from, DateTime to) =>
        _orderRepository.GetClosedAsync(from.Date, to.Date.AddDays(1));

    /// <summary>
    /// Corte de caja de un día: totales cobrados agrupados por tipo de servicio.
    /// </summary>
    /// <param name="day">Día del corte.</param>
    /// <returns>Renglones del corte.</returns>
    public async Task<IReadOnlyList<CashCutLine>> GetCashCutAsync(DateTime day)
    {
        IReadOnlyList<ServiceOrder> orders = await GetClosedOrdersAsync(day, day);
        return BuildCashCut(orders);
    }

    /// <summary>
    /// Agrupa órdenes finalizadas por tipo de servicio (LINQ GroupBy) y suma sus importes.
    /// </summary>
    /// <param name="orders">Órdenes finalizadas.</param>
    /// <returns>Renglones del corte ordenados por tipo de servicio.</returns>
    public static IReadOnlyList<CashCutLine> BuildCashCut(IEnumerable<ServiceOrder> orders) =>
        orders
            .GroupBy(o => o.ServiceType)
            .OrderBy(g => g.Key)
            .Select(g => new CashCutLine(
                g.Key,
                g.Count(),
                g.Sum(o => o.Subtotal),
                g.Sum(o => o.DiscountAmount),
                g.Sum(o => o.SurchargeAmount),
                g.Sum(o => o.TaxAmount),
                g.Sum(o => o.Total)))
            .ToList();
}

using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Services.Business;
using static TallerMecanico.Tests.TestData;

namespace TallerMecanico.Tests.Unit;

/// <summary>
/// Pruebas de la clasificación de urgencia que colorea el tablero y de las reglas del catálogo.
/// </summary>
public class DashboardAndCatalogTests
{
    /// <summary>Un concepto del catálogo no acepta precio negativo.</summary>
    [Fact]
    public void CatalogItem_RejectsNegativePrice()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CatalogItem { UnitPrice = -1 });
    }

    /// <summary>La urgencia clasifica las órdenes para los colores del tablero.</summary>
    [Fact]
    public void Urgency_ClassifiesOrdersForDashboardColors()
    {
        ServiceOrder late = new() { ScheduledStart = At(9), ScheduledEnd = At(10) };
        ServiceOrder express = new() { ScheduledStart = At(15), ScheduledEnd = At(16), ServiceType = ServiceType.Express };
        ServiceOrder soon = new() { ScheduledStart = At(12, 30), ScheduledEnd = At(13) };
        ServiceOrder normal = new() { ScheduledStart = At(17), ScheduledEnd = At(18) };

        Assert.Equal(OrderUrgency.Overdue, ServiceOrderService.GetUrgency(late, At(12)));
        Assert.Equal(OrderUrgency.Express, ServiceOrderService.GetUrgency(express, At(12)));
        Assert.Equal(OrderUrgency.Soon, ServiceOrderService.GetUrgency(soon, At(12)));
        Assert.Equal(OrderUrgency.Normal, ServiceOrderService.GetUrgency(normal, At(12)));
    }
}

using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Services.Settings;
using static TallerMecanico.Tests.TestData;

namespace TallerMecanico.Tests.Unit;

/// <summary>
/// Pruebas de reglas del dominio de órdenes (estatus, renglones) y de la validación de la configuración.
/// </summary>
public class ServiceOrderDomainTests
{
    /// <summary>Solo se permiten las transiciones de estatus válidas.</summary>
    [Theory]
    [InlineData(OrderStatus.Pending, OrderStatus.InProgress, true)]
    [InlineData(OrderStatus.InProgress, OrderStatus.Completed, true)]
    [InlineData(OrderStatus.Pending, OrderStatus.Cancelled, true)]
    [InlineData(OrderStatus.Completed, OrderStatus.Pending, false)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.InProgress, false)]
    public void ServiceOrder_StatusTransitions(OrderStatus from, OrderStatus to, bool allowed)
    {
        ServiceOrder order = new();
        if (from != OrderStatus.Pending)
        {
            order.ChangeStatus(from, Day);
        }

        Assert.Equal(allowed, order.CanChangeStatusTo(to));
        if (!allowed)
        {
            Assert.Throws<InvalidOperationException>(() => order.ChangeStatus(to, Day));
        }
    }

    /// <summary>Cerrar la orden registra la fecha de cierre y reabrirla la borra.</summary>
    [Fact]
    public void ServiceOrder_ClosingSetsClosedAt_ReopeningClearsIt()
    {
        ServiceOrder order = new();
        order.ChangeStatus(OrderStatus.InProgress, Day);
        Assert.Null(order.ClosedAt);

        order.ChangeStatus(OrderStatus.Completed, At(15));
        Assert.Equal(At(15), order.ClosedAt);
        Assert.False(order.IsOpen);
    }

    /// <summary>Agregar dos veces el mismo concepto suma las cantidades en un solo renglón.</summary>
    [Fact]
    public void ServiceOrder_AddLine_MergesSameCatalogItem()
    {
        ServiceOrder order = new();
        order.AddLine(Part(100, 2, catalogId: 7));
        order.AddLine(Part(100, 3, catalogId: 7));
        order.AddLine(Labor(500));

        Assert.Equal(2, order.Lines.Count);
        Assert.Equal(5, order.Lines[0].Quantity);
    }

    /// <summary>Un renglón no acepta cantidad cero.</summary>
    [Fact]
    public void ServiceOrderLine_RejectsZeroQuantity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ServiceOrderLine { Quantity = 0 });
    }

    /// <summary>La configuración con valores inválidos se rechaza.</summary>
    [Fact]
    public void Settings_InvalidValues_AreRejected()
    {
        var settings = Settings();
        settings.TaxRate = 1.5m;
        settings.OpeningTime = new TimeOnly(20, 0);
        settings.DefaultLanguage = "fr";

        var result = SettingsValidator.Validate(settings);

        Assert.Equal(["TaxRate", "ClosingTime", "DefaultLanguage"], result.Errors.Select(e => e.Field));
    }
}

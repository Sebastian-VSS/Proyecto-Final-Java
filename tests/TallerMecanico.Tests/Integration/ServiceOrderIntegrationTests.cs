using TallerMecanico.Data.Repositories;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.ValueObjects;

namespace TallerMecanico.Tests.Integration;

/// <summary>
/// Pruebas de integración del guardado de órdenes de servicio (encabezado + renglones en una SqlTransaction).
/// </summary>
[Collection(DatabaseCollection.Name)]
[Trait("Category", "Integration")]
public class ServiceOrderIntegrationTests
{
    /// <summary>Base de datos de prueba compartida por las pruebas de la clase.</summary>
    private readonly DatabaseFixture _db;
    /// <summary>Repositorio del catálogo sobre la base de prueba.</summary>
    private readonly CatalogRepository _catalog;
    /// <summary>Repositorio de órdenes sobre la base de prueba.</summary>
    private readonly ServiceOrderRepository _orders;

    /// <summary>Crea los repositorios sobre la base de prueba.</summary>
    public ServiceOrderIntegrationTests(DatabaseFixture db)
    {
        _db = db;
        _catalog = new CatalogRepository(db.ConnectionFactory);
        _orders = new ServiceOrderRepository(db.ConnectionFactory);
    }

    /// <summary>Una orden se guarda con sus renglones y después se actualiza, en transacción.</summary>
    [Fact]
    public async Task ServiceOrder_InsertWithLines_ThenUpdate_InTransaction()
    {
        (Customer customer, Vehicle vehicle) = await _db.CreateCustomerWithVehicleAsync();
        CatalogItem item = (await _catalog.SearchAsync("REF-FACE")).Single();
        DateTime start = DateTime.Today.AddDays(30).AddHours(9);
        ServiceOrder order = new()
        {
            CustomerId = customer.Id,
            VehicleId = vehicle.Id,
            TechnicianId = 1,
            ScheduledStart = start,
            ScheduledEnd = start.AddHours(1),
            Diagnosis = "Prueba de integración"
        };
        order.AddLine(ServiceOrderLine.FromCatalogItem(item, 2));
        order.ApplyCost(new CostBreakdown(280m, 0, 0, 44.8m, []));

        int id = await _orders.InsertAsync(order);
        order.ChangeStatus(OrderStatus.Completed, start.AddHours(1));
        await _orders.UpdateAsync(order);
        ServiceOrder? loaded = await _orders.GetByIdAsync(id);

        Assert.NotNull(loaded);
        Assert.Equal(OrderStatus.Completed, loaded.Status);
        Assert.Equal(324.80m, loaded.Total);
        ServiceOrderLine line = Assert.Single(loaded.Lines);
        Assert.Equal(("REF-FACE", 2m), (line.Code, line.Quantity));
        Assert.Equal(1, await _db.ScalarAsync<int>(
            "SELECT COUNT(*) FROM dbo.ServiceOrderLines WHERE ServiceOrderId = @Id", ("@Id", id)));
    }

    /// <summary>Si un renglón es inválido también se revierte el encabezado de la orden (rollback).</summary>
    [Fact]
    public async Task ServiceOrder_InvalidLine_RollsBackHeader()
    {
        (Customer customer, Vehicle vehicle) = await _db.CreateCustomerWithVehicleAsync();
        int before = await _db.ScalarAsync<int>("SELECT COUNT(*) FROM dbo.ServiceOrders");
        DateTime start = DateTime.Today.AddDays(31).AddHours(9);
        ServiceOrder order = new()
        {
            CustomerId = customer.Id, VehicleId = vehicle.Id, TechnicianId = 1,
            ScheduledStart = start, ScheduledEnd = start.AddHours(1), Diagnosis = "Rollback"
        };
        order.AddLine(new ServiceOrderLine { CatalogItemId = 999_999, Description = "No existe", Quantity = 1, UnitPrice = 1 });

        await Assert.ThrowsAnyAsync<Exception>(() => _orders.InsertAsync(order));

        Assert.Equal(before, await _db.ScalarAsync<int>("SELECT COUNT(*) FROM dbo.ServiceOrders"));
    }
}

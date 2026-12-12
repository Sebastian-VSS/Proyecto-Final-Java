using TallerMecanico.Data.Repositories;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Validation;
using TallerMecanico.Services.Business;
using TallerMecanico.Services.Settings;

namespace TallerMecanico.Tests.Integration;

/// <summary>
/// Pruebas de integración del módulo de clientes y de la agenda contra una instancia real de SQL Server.
/// Cada prueba crea sus propios datos con valores únicos para no depender del orden de ejecución.
/// </summary>
[Collection(DatabaseCollection.Name)]
[Trait("Category", "Integration")]
public class CustomerIntegrationTests
{
    /// <summary>Base de datos de prueba compartida por las pruebas de la clase.</summary>
    private readonly DatabaseFixture _db;
    /// <summary>Repositorio de clientes sobre la base de prueba.</summary>
    private readonly CustomerRepository _customers;
    /// <summary>Repositorio de vehículos sobre la base de prueba.</summary>
    private readonly VehicleRepository _vehicles;

    /// <summary>Crea los repositorios sobre la base de prueba.</summary>
    public CustomerIntegrationTests(DatabaseFixture db)
    {
        _db = db;
        _customers = new CustomerRepository(db.ConnectionFactory);
        _vehicles = new VehicleRepository(db.ConnectionFactory);
    }

    /// <summary>El script SQL crea la base con sus datos de ejemplo.</summary>
    [Fact]
    public async Task Script_CreatesSeedData()
    {
        Assert.Equal(4, await _db.ScalarAsync<int>("SELECT COUNT(*) FROM dbo.Technicians"));
        Assert.True(await _db.ScalarAsync<int>("SELECT COUNT(*) FROM dbo.CatalogItems") >= 20);
    }

    /// <summary>Un cliente se inserta, se lee y se actualiza sin perder datos.</summary>
    [Fact]
    public async Task Customer_Crud_RoundTrip()
    {
        (Customer customer, _) = await _db.CreateCustomerWithVehicleAsync();

        customer.Address = "Calle Actualizada 123";
        customer.IsMember = true;
        await _customers.UpdateAsync(customer);
        Customer? loaded = await _customers.GetByIdAsync(customer.Id);

        Assert.NotNull(loaded);
        Assert.Equal("Calle Actualizada 123", loaded.Address);
        Assert.True(loaded.IsMember);
        Assert.Equal(1, loaded.VehicleCount);
    }

    /// <summary>La búsqueda encuentra clientes por nombre, teléfono y placas.</summary>
    [Fact]
    public async Task Customer_Search_FindsByNamePhoneAndPlate()
    {
        (Customer customer, Vehicle vehicle) = await _db.CreateCustomerWithVehicleAsync();

        Assert.Contains(await _customers.SearchAsync(customer.Phone[..6]), c => c.Id == customer.Id);
        Assert.Contains(await _customers.SearchAsync(vehicle.Plate.ToLowerInvariant()), c => c.Id == customer.Id);
    }

    /// <summary>La baja de un cliente es lógica y da de baja sus vehículos en la misma transacción.</summary>
    [Fact]
    public async Task Customer_Deactivate_IsLogicalAndCascadesToVehiclesInTransaction()
    {
        (Customer customer, Vehicle vehicle) = await _db.CreateCustomerWithVehicleAsync();

        await _customers.DeactivateAsync(customer.Id);

        Assert.DoesNotContain(await _customers.SearchAsync(customer.Phone), c => c.Id == customer.Id);
        Assert.Contains(await _customers.SearchAsync(customer.Phone, includeInactive: true), c => c.Id == customer.Id);
        Assert.False((await _vehicles.GetByIdAsync(vehicle.Id))!.IsActive);
    }

    /// <summary>Un intento de inyección SQL en la búsqueda se trata como texto normal.</summary>
    [Fact]
    public async Task Search_SqlInjectionAttempt_IsTreatedAsPlainText()
    {
        IReadOnlyList<Customer> result = await _customers.SearchAsync("'; DROP TABLE dbo.Customers; --");

        Assert.Empty(result);
        Assert.True(await _db.ScalarAsync<int>("SELECT COUNT(*) FROM dbo.Customers") > 0);
    }

    /// <summary>El servicio rechaza placas que ya tiene otro vehículo activo.</summary>
    [Fact]
    public async Task CustomerService_DuplicatePlate_IsRejected()
    {
        (Customer customer, Vehicle vehicle) = await _db.CreateCustomerWithVehicleAsync();
        CustomerService service = new(_customers, _vehicles);
        Vehicle duplicate = new() { CustomerId = customer.Id, Plate = vehicle.Plate, Make = "Ford", Model = "Ka", Year = 2015 };

        BusinessValidationException ex = await Assert.ThrowsAsync<BusinessValidationException>(() => service.SaveVehicleAsync(duplicate));

        Assert.Equal("Val_PlateDuplicate", Assert.Single(ex.Result.Errors).MessageKey);
    }

    /// <summary>El conflicto de horario se detecta contra la agenda real guardada en la base.</summary>
    [Fact]
    public async Task ScheduleConflict_IsDetectedAgainstRealAgenda()
    {
        (Customer customer, Vehicle vehicle) = await _db.CreateCustomerWithVehicleAsync();
        CatalogItem labor = (await new CatalogRepository(_db.ConnectionFactory).SearchAsync("MO-DIAG")).Single();
        JsonSettingsService settings = new(Path.Combine(Path.GetTempPath(), $"settings_{Guid.NewGuid():N}.json"));
        settings.Load();
        ServiceOrderService service = new(
            new ServiceOrderRepository(_db.ConnectionFactory), new TechnicianRepository(_db.ConnectionFactory), settings);
        DateTime start = DateTime.Today.AddDays(40).AddHours(10);

        ServiceOrder Build(DateTime s, DateTime e)
        {
            ServiceOrder order = new()
            {
                CustomerId = customer.Id, VehicleId = vehicle.Id, TechnicianId = 2,
                ScheduledStart = s, ScheduledEnd = e, Diagnosis = "Agenda de prueba"
            };
            order.AddLine(ServiceOrderLine.FromCatalogItem(labor, 1));
            return order;
        }

        await service.SaveAsync(Build(start, start.AddHours(2)));                  // 10:00–12:00
        await service.SaveAsync(Build(start.AddHours(2), start.AddHours(3)));      // 12:00–13:00 (contigua)
        BusinessValidationException ex = await Assert.ThrowsAsync<BusinessValidationException>(
            () => service.SaveAsync(Build(start.AddHours(1), start.AddHours(2))));  // 11:00–12:00 traslapa

        Assert.Equal("Schedule_Conflict", Assert.Single(ex.Result.Errors).MessageKey);
    }
}

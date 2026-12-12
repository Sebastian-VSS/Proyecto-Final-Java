using TallerMecanico.Domain.Entities;
using TallerMecanico.Services.Business;

namespace TallerMecanico.Tests.Unit;

/// <summary>
/// Pruebas de las validaciones de captura de clientes y vehículos.
/// </summary>
public class CustomerValidationTests
{
    /// <summary>Fecha fija para que la validación del año del vehículo no dependa del reloj.</summary>
    private static readonly DateTime Today = new(2026, 12, 7);

    /// <summary>Un cliente con datos correctos pasa la validación.</summary>
    [Fact]
    public void Customer_ValidData_IsValid()
    {
        Customer customer = new() { FullName = "Juan Pérez", Phone = "5551234567", Email = "JUAN@Correo.com " };

        Assert.True(CustomerService.Validate(customer).IsValid);
        Assert.Equal("juan@correo.com", customer.Email); // Normalizado por la propiedad encapsulada.
    }

    /// <summary>Cada dato inválido del cliente se reporta en su campo.</summary>
    [Theory]
    [InlineData("Jo", "5551234567", "", "FullName")]
    [InlineData("Juan Pérez", "555-123", "", "Phone")]
    [InlineData("Juan Pérez", "5551234567", "correo-invalido", "Email")]
    public void Customer_InvalidData_ReportsField(string name, string phone, string email, string field)
    {
        Customer customer = new() { FullName = name, Phone = phone, Email = email };

        Assert.Contains(CustomerService.Validate(customer).Errors, e => e.Field == field);
    }

    /// <summary>Las placas se normalizan y se validan.</summary>
    [Fact]
    public void Vehicle_PlateIsNormalized_AndValidated()
    {
        Vehicle vehicle = new() { Plate = " abc 1234 ", Make = "Nissan", Model = "Versa", Year = 2019 };

        Assert.Equal("ABC1234", vehicle.Plate);
        Assert.True(CustomerService.Validate(vehicle, Today).IsValid);
    }

    /// <summary>Cada dato inválido del vehículo se reporta en su campo.</summary>
    [Theory]
    [InlineData("AB", 2019, "", "Plate")]
    [InlineData("ABC1234", 1900, "", "Year")]
    [InlineData("ABC1234", 2019, "IOQ12345678901234", "Vin")]
    public void Vehicle_InvalidData_ReportsField(string plate, int year, string vin, string field)
    {
        Vehicle vehicle = new() { Plate = plate, Make = "Ford", Model = "Ranger", Year = year, Vin = vin };

        Assert.Contains(CustomerService.Validate(vehicle, Today).Errors, e => e.Field == field);
    }
}

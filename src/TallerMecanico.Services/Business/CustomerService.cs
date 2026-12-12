using System.Text.RegularExpressions;
using TallerMecanico.Domain.Abstractions;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Validation;

namespace TallerMecanico.Services.Business;

/// <summary>
/// Lógica de negocio de clientes y vehículos: validaciones, reglas de duplicados y persistencia.
/// </summary>
public sealed partial class CustomerService
{
    /// <summary>Repositorio de clientes.</summary>
    private readonly ICustomerRepository _customerRepository;
    /// <summary>Repositorio de vehículos.</summary>
    private readonly IVehicleRepository _vehicleRepository;

    /// <summary>
    /// Crea el servicio.
    /// </summary>
    /// <param name="customerRepository">Repositorio de clientes.</param>
    /// <param name="vehicleRepository">Repositorio de vehículos.</param>
    public CustomerService(ICustomerRepository customerRepository, IVehicleRepository vehicleRepository)
    {
        _customerRepository = customerRepository;
        _vehicleRepository = vehicleRepository;
    }

    /// <summary>Búsqueda en tiempo real por nombre, teléfono, correo o placas.</summary>
    /// <param name="term">Texto capturado.</param>
    /// <param name="includeInactive">Incluir dados de baja.</param>
    /// <returns>Clientes encontrados.</returns>
    public Task<IReadOnlyList<Customer>> SearchAsync(string term, bool includeInactive = false) =>
        _customerRepository.SearchAsync(term, includeInactive);

    /// <summary>Vehículos activos de un cliente.</summary>
    /// <param name="customerId">Cliente.</param>
    /// <returns>Vehículos.</returns>
    public Task<IReadOnlyList<Vehicle>> GetVehiclesAsync(int customerId) => _vehicleRepository.GetByCustomerAsync(customerId);

    /// <summary>
    /// Valida las reglas de formato de un cliente (sin consultar la base de datos).
    /// </summary>
    /// <param name="customer">Cliente.</param>
    /// <returns>Errores encontrados.</returns>
    public static ValidationResult Validate(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        return new ValidationResult()
            .AddIf(customer.FullName.Length is < 3 or > 120, nameof(Customer.FullName), "Val_FullName")
            .AddIf(!PhonePattern().IsMatch(customer.Phone), nameof(Customer.Phone), "Val_Phone")
            .AddIf(customer.Email.Length > 0 && !EmailPattern().IsMatch(customer.Email), nameof(Customer.Email), "Val_Email")
            .AddIf(customer.Address.Length > 200, nameof(Customer.Address), "Val_MaxLength", 200);
    }

    /// <summary>
    /// Valida las reglas de formato de un vehículo.
    /// </summary>
    /// <param name="vehicle">Vehículo.</param>
    /// <param name="today">Fecha actual (para el rango de años).</param>
    /// <returns>Errores encontrados.</returns>
    public static ValidationResult Validate(Vehicle vehicle, DateTime today)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        return new ValidationResult()
            .AddIf(!PlatePattern().IsMatch(vehicle.Plate), nameof(Vehicle.Plate), "Val_Plate")
            .AddIf(string.IsNullOrWhiteSpace(vehicle.Make), nameof(Vehicle.Make), "Val_Required")
            .AddIf(string.IsNullOrWhiteSpace(vehicle.Model), nameof(Vehicle.Model), "Val_Required")
            .AddIf(vehicle.Year < 1950 || vehicle.Year > today.Year + 1, nameof(Vehicle.Year), "Val_Year", 1950, today.Year + 1)
            .AddIf(vehicle.Vin.Length > 0 && !VinPattern().IsMatch(vehicle.Vin), nameof(Vehicle.Vin), "Val_Vin");
    }

    /// <summary>
    /// Valida y guarda (inserta o actualiza) un cliente.
    /// </summary>
    /// <param name="customer">Cliente.</param>
    /// <returns>Tarea asíncrona.</returns>
    /// <exception cref="BusinessValidationException">Si hay errores de validación.</exception>
    public async Task SaveAsync(Customer customer)
    {
        ValidationResult result = Validate(customer);
        if (result.IsValid && await _customerRepository.PhoneExistsAsync(customer.Phone, customer.Id))
        {
            result.Add(nameof(Customer.Phone), "Val_PhoneDuplicate");
        }

        if (!result.IsValid)
        {
            throw new BusinessValidationException(result);
        }

        if (customer.IsNew)
        {
            await _customerRepository.InsertAsync(customer);
        }
        else
        {
            await _customerRepository.UpdateAsync(customer);
        }
    }

    /// <summary>
    /// Valida y guarda un vehículo.
    /// </summary>
    /// <param name="vehicle">Vehículo.</param>
    /// <returns>Tarea asíncrona.</returns>
    /// <exception cref="BusinessValidationException">Si hay errores de validación.</exception>
    public async Task SaveVehicleAsync(Vehicle vehicle)
    {
        ValidationResult result = Validate(vehicle, DateTime.Today);
        result.AddIf(vehicle.CustomerId <= 0, nameof(Vehicle.CustomerId), "Val_Required");
        if (result.IsValid && await _vehicleRepository.PlateExistsAsync(vehicle.Plate, vehicle.Id))
        {
            result.Add(nameof(Vehicle.Plate), "Val_PlateDuplicate");
        }

        if (!result.IsValid)
        {
            throw new BusinessValidationException(result);
        }

        if (vehicle.IsNew)
        {
            await _vehicleRepository.InsertAsync(vehicle);
        }
        else
        {
            await _vehicleRepository.UpdateAsync(vehicle);
        }
    }

    /// <summary>Baja lógica del cliente y sus vehículos.</summary>
    /// <param name="customerId">Cliente.</param>
    /// <returns>Tarea asíncrona.</returns>
    public Task DeactivateAsync(int customerId) => _customerRepository.DeactivateAsync(customerId);

    /// <summary>Baja lógica de un vehículo.</summary>
    /// <param name="vehicleId">Vehículo.</param>
    /// <returns>Tarea asíncrona.</returns>
    public Task DeactivateVehicleAsync(int vehicleId) => _vehicleRepository.DeactivateAsync(vehicleId);

    /// <summary>Teléfono de 10 dígitos.</summary>
    [GeneratedRegex(@"^\d{10}$")]
    private static partial Regex PhonePattern();

    /// <summary>Correo electrónico con formato básico usuario@dominio.ext.</summary>
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[a-z]{2,}$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailPattern();

    /// <summary>Placas de 5 a 10 caracteres alfanuméricos o guiones.</summary>
    [GeneratedRegex(@"^[A-Z0-9-]{5,10}$")]
    private static partial Regex PlatePattern();

    /// <summary>VIN de 17 caracteres sin las letras I, O, Q.</summary>
    [GeneratedRegex(@"^[A-HJ-NPR-Z0-9]{17}$")]
    private static partial Regex VinPattern();
}

using TallerMecanico.Domain.Entities;

namespace TallerMecanico.Domain.Abstractions;

/// <summary>
/// Contrato de acceso a datos de clientes. La implementación vive en la capa de datos (SQL Server),
/// lo que permite a la capa de servicios trabajar sin conocer ADO.NET (inversión de dependencias).
/// </summary>
public interface ICustomerRepository
{
    /// <summary>Busca clientes por nombre, teléfono, correo o placas.</summary>
    /// <param name="term">Texto a buscar; vacío devuelve todos.</param>
    /// <param name="includeInactive">Incluir clientes dados de baja.</param>
    /// <returns>Clientes encontrados ordenados por nombre.</returns>
    Task<IReadOnlyList<Customer>> SearchAsync(string term, bool includeInactive = false);

    /// <summary>Obtiene un cliente por id.</summary>
    /// <param name="id">Identificador.</param>
    /// <returns>El cliente o <c>null</c>.</returns>
    Task<Customer?> GetByIdAsync(int id);

    /// <summary>Inserta un cliente y devuelve su id.</summary>
    /// <param name="customer">Cliente nuevo.</param>
    /// <returns>Id generado.</returns>
    Task<int> InsertAsync(Customer customer);

    /// <summary>Actualiza un cliente.</summary>
    /// <param name="customer">Cliente con cambios.</param>
    /// <returns>Tarea asíncrona.</returns>
    Task UpdateAsync(Customer customer);

    /// <summary>Baja lógica del cliente y sus vehículos (en una transacción).</summary>
    /// <param name="id">Identificador.</param>
    /// <returns>Tarea asíncrona.</returns>
    Task DeactivateAsync(int id);

    /// <summary>Indica si ya existe otro cliente activo con el mismo teléfono.</summary>
    /// <param name="phone">Teléfono.</param>
    /// <param name="excludeId">Id a excluir (edición).</param>
    /// <returns><c>true</c> si está duplicado.</returns>
    Task<bool> PhoneExistsAsync(string phone, int excludeId);
}

/// <summary>Contrato de acceso a datos de vehículos.</summary>
public interface IVehicleRepository
{
    /// <summary>Vehículos activos de un cliente.</summary>
    /// <param name="customerId">Cliente.</param>
    /// <returns>Lista de vehículos.</returns>
    Task<IReadOnlyList<Vehicle>> GetByCustomerAsync(int customerId);

    /// <summary>Obtiene un vehículo por id.</summary>
    /// <param name="id">Identificador.</param>
    /// <returns>El vehículo o <c>null</c>.</returns>
    Task<Vehicle?> GetByIdAsync(int id);

    /// <summary>Inserta un vehículo.</summary>
    /// <param name="vehicle">Vehículo nuevo.</param>
    /// <returns>Id generado.</returns>
    Task<int> InsertAsync(Vehicle vehicle);

    /// <summary>Actualiza un vehículo.</summary>
    /// <param name="vehicle">Vehículo con cambios.</param>
    /// <returns>Tarea asíncrona.</returns>
    Task UpdateAsync(Vehicle vehicle);

    /// <summary>Baja lógica del vehículo.</summary>
    /// <param name="id">Identificador.</param>
    /// <returns>Tarea asíncrona.</returns>
    Task DeactivateAsync(int id);

    /// <summary>Indica si las placas ya están registradas en otro vehículo activo.</summary>
    /// <param name="plate">Placas.</param>
    /// <param name="excludeId">Id a excluir (edición).</param>
    /// <returns><c>true</c> si están duplicadas.</returns>
    Task<bool> PlateExistsAsync(string plate, int excludeId);
}

/// <summary>Contrato de acceso a datos de técnicos.</summary>
public interface ITechnicianRepository
{
    /// <summary>Técnicos activos.</summary>
    /// <returns>Lista ordenada por nombre.</returns>
    Task<IReadOnlyList<Technician>> GetActiveAsync();
}

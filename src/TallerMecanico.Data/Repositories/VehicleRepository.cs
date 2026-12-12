using Microsoft.Data.SqlClient;
using TallerMecanico.Domain.Abstractions;
using TallerMecanico.Domain.Entities;

namespace TallerMecanico.Data.Repositories;

/// <summary>
/// Repositorio ADO.NET de vehículos.
/// </summary>
public sealed class VehicleRepository : IVehicleRepository
{
    /// <summary>Columnas que leen todas las consultas de vehículos.</summary>
    private const string SelectColumns =
        "SELECT VehicleId, CustomerId, Plate, Make, Model, [Year], Vin, Color, IsActive FROM dbo.Vehicles";

    /// <summary>Fábrica que crea las conexiones a SQL Server.</summary>
    private readonly SqlConnectionFactory _connectionFactory;

    /// <summary>
    /// Crea el repositorio.
    /// </summary>
    /// <param name="connectionFactory">Fábrica de conexiones.</param>
    public VehicleRepository(SqlConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    /// <inheritdoc />
    public async Task<IReadOnlyList<Vehicle>> GetByCustomerAsync(int customerId)
    {
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(SelectColumns + " WHERE CustomerId = @CustomerId AND IsActive = 1 ORDER BY Plate;", connection);
        command.AddInt("@CustomerId", customerId);

        List<Vehicle> vehicles = [];
        using SqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            vehicles.Add(Map(reader));
        }

        return vehicles;
    }

    /// <inheritdoc />
    public async Task<Vehicle?> GetByIdAsync(int id)
    {
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(SelectColumns + " WHERE VehicleId = @Id;", connection);
        command.AddInt("@Id", id);
        using SqlDataReader reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    /// <inheritdoc />
    public async Task<int> InsertAsync(Vehicle vehicle)
    {
        const string sql = """
            INSERT INTO dbo.Vehicles (CustomerId, Plate, Make, Model, [Year], Vin, Color, IsActive)
            OUTPUT INSERTED.VehicleId
            VALUES (@CustomerId, @Plate, @Make, @Model, @Year, @Vin, @Color, 1);
            """;

        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        AddVehicleParameters(command, vehicle);
        vehicle.Id = (int)(await command.ExecuteScalarAsync())!;
        return vehicle.Id;
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Vehicle vehicle)
    {
        const string sql = """
            UPDATE dbo.Vehicles
            SET CustomerId = @CustomerId, Plate = @Plate, Make = @Make, Model = @Model,
                [Year] = @Year, Vin = @Vin, Color = @Color
            WHERE VehicleId = @Id;
            """;

        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        AddVehicleParameters(command, vehicle);
        command.AddInt("@Id", vehicle.Id);
        await command.ExecuteNonQueryAsync();
    }

    /// <inheritdoc />
    public async Task DeactivateAsync(int id)
    {
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new("UPDATE dbo.Vehicles SET IsActive = 0 WHERE VehicleId = @Id;", connection);
        command.AddInt("@Id", id);
        await command.ExecuteNonQueryAsync();
    }

    /// <inheritdoc />
    public async Task<bool> PlateExistsAsync(string plate, int excludeId)
    {
        const string sql = "SELECT COUNT(*) FROM dbo.Vehicles WHERE Plate = @Plate AND IsActive = 1 AND VehicleId <> @Id;";
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        command.AddText("@Plate", plate, 15);
        command.AddInt("@Id", excludeId);
        return (int)(await command.ExecuteScalarAsync())! > 0;
    }

    /// <summary>Agrega los parámetros comunes de inserción/actualización.</summary>
    private static void AddVehicleParameters(SqlCommand command, Vehicle vehicle)
    {
        command.AddInt("@CustomerId", vehicle.CustomerId);
        command.AddText("@Plate", vehicle.Plate, 15);
        command.AddText("@Make", vehicle.Make, 50);
        command.AddText("@Model", vehicle.Model, 50);
        command.Parameters.Add("@Year", System.Data.SqlDbType.SmallInt).Value = (short)vehicle.Year;
        command.AddText("@Vin", vehicle.Vin, 17, emptyAsNull: true);
        command.AddText("@Color", vehicle.Color, 30, emptyAsNull: true);
    }

    /// <summary>Convierte el registro actual del lector en una entidad.</summary>
    private static Vehicle Map(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(reader.GetOrdinal("VehicleId")),
        CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
        Plate = reader.GetString(reader.GetOrdinal("Plate")),
        Make = reader.GetString(reader.GetOrdinal("Make")),
        Model = reader.GetString(reader.GetOrdinal("Model")),
        Year = reader.GetInt16(reader.GetOrdinal("Year")),
        Vin = reader.GetStringOrEmpty("Vin"),
        Color = reader.GetStringOrEmpty("Color"),
        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
    };
}

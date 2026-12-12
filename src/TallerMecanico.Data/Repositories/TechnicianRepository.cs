using Microsoft.Data.SqlClient;
using TallerMecanico.Domain.Abstractions;
using TallerMecanico.Domain.Entities;

namespace TallerMecanico.Data.Repositories;

/// <summary>
/// Repositorio ADO.NET de técnicos.
/// </summary>
public sealed class TechnicianRepository : ITechnicianRepository
{
    /// <summary>Fábrica que crea las conexiones a SQL Server.</summary>
    private readonly SqlConnectionFactory _connectionFactory;

    /// <summary>
    /// Crea el repositorio.
    /// </summary>
    /// <param name="connectionFactory">Fábrica de conexiones.</param>
    public TechnicianRepository(SqlConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    /// <inheritdoc />
    public async Task<IReadOnlyList<Technician>> GetActiveAsync()
    {
        const string sql = """
            SELECT TechnicianId, FullName, Phone, Specialty, IsActive
            FROM dbo.Technicians
            WHERE IsActive = @IsActive
            ORDER BY FullName;
            """;

        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        command.AddBool("@IsActive", true);

        List<Technician> technicians = [];
        using SqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            technicians.Add(new Technician
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Phone = reader.GetString(2),
                Specialty = reader.GetString(3),
                IsActive = reader.GetBoolean(4)
            });
        }

        return technicians;
    }
}

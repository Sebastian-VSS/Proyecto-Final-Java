using Microsoft.Data.SqlClient;
using TallerMecanico.Domain.Abstractions;
using TallerMecanico.Domain.Entities;

namespace TallerMecanico.Data.Repositories;

/// <summary>
/// Repositorio ADO.NET de clientes. Todas las consultas son parametrizadas.
/// </summary>
public sealed class CustomerRepository : ICustomerRepository
{
    /// <summary>Consulta base de clientes; incluye cuántos vehículos activos tiene cada uno.</summary>
    private const string SelectColumns = """
        SELECT c.CustomerId, c.FullName, c.Phone, c.Email, c.Address, c.IsMember, c.IsActive, c.CreatedAt,
               (SELECT COUNT(*) FROM dbo.Vehicles v WHERE v.CustomerId = c.CustomerId AND v.IsActive = 1) AS VehicleCount
        FROM dbo.Customers c
        """;

    /// <summary>Fábrica que crea las conexiones a SQL Server.</summary>
    private readonly SqlConnectionFactory _connectionFactory;

    /// <summary>
    /// Crea el repositorio.
    /// </summary>
    /// <param name="connectionFactory">Fábrica de conexiones.</param>
    public CustomerRepository(SqlConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    /// <inheritdoc />
    public async Task<IReadOnlyList<Customer>> SearchAsync(string term, bool includeInactive = false)
    {
        const string sql = SelectColumns + """

            WHERE (@IncludeInactive = 1 OR c.IsActive = 1)
              AND (@Term = N''
                   OR c.FullName LIKE @Pattern OR c.Phone LIKE @Pattern OR c.Email LIKE @Pattern
                   OR EXISTS (SELECT 1 FROM dbo.Vehicles v WHERE v.CustomerId = c.CustomerId AND v.Plate LIKE @Pattern))
            ORDER BY c.FullName;
            """;

        term ??= string.Empty;
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        command.AddBool("@IncludeInactive", includeInactive);
        command.AddText("@Term", term.Trim(), 120);
        command.AddText("@Pattern", SqlHelpers.ToLikePattern(term), 130);

        List<Customer> customers = [];
        using SqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            customers.Add(Map(reader));
        }

        return customers;
    }

    /// <inheritdoc />
    public async Task<Customer?> GetByIdAsync(int id)
    {
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(SelectColumns + " WHERE c.CustomerId = @Id;", connection);
        command.AddInt("@Id", id);
        using SqlDataReader reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    /// <inheritdoc />
    public async Task<int> InsertAsync(Customer customer)
    {
        const string sql = """
            INSERT INTO dbo.Customers (FullName, Phone, Email, Address, IsMember, IsActive)
            OUTPUT INSERTED.CustomerId
            VALUES (@FullName, @Phone, @Email, @Address, @IsMember, 1);
            """;

        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        AddCustomerParameters(command, customer);
        customer.Id = (int)(await command.ExecuteScalarAsync())!;
        customer.IsActive = true;
        return customer.Id;
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Customer customer)
    {
        const string sql = """
            UPDATE dbo.Customers
            SET FullName = @FullName, Phone = @Phone, Email = @Email, Address = @Address, IsMember = @IsMember
            WHERE CustomerId = @Id;
            """;

        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        AddCustomerParameters(command, customer);
        command.AddInt("@Id", customer.Id);
        await command.ExecuteNonQueryAsync();
    }

    /// <inheritdoc />
    public async Task DeactivateAsync(int id)
    {
        using SqlConnection connection = await _connectionFactory.OpenAsync();

        // Operación crítica: el cliente y sus vehículos se dan de baja juntos o no se da de baja nada.
        using SqlTransaction transaction = connection.BeginTransaction();
        try
        {
            using (SqlCommand vehicles = new("UPDATE dbo.Vehicles SET IsActive = 0 WHERE CustomerId = @Id;", connection, transaction))
            {
                vehicles.AddInt("@Id", id);
                await vehicles.ExecuteNonQueryAsync();
            }

            using (SqlCommand customer = new("UPDATE dbo.Customers SET IsActive = 0 WHERE CustomerId = @Id;", connection, transaction))
            {
                customer.AddInt("@Id", id);
                await customer.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> PhoneExistsAsync(string phone, int excludeId)
    {
        const string sql = "SELECT COUNT(*) FROM dbo.Customers WHERE Phone = @Phone AND IsActive = 1 AND CustomerId <> @Id;";
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        command.AddText("@Phone", phone, 20);
        command.AddInt("@Id", excludeId);
        return (int)(await command.ExecuteScalarAsync())! > 0;
    }

    /// <summary>Agrega los parámetros comunes de inserción/actualización.</summary>
    private static void AddCustomerParameters(SqlCommand command, Customer customer)
    {
        command.AddText("@FullName", customer.FullName, 120);
        command.AddText("@Phone", customer.Phone, 20);
        command.AddText("@Email", customer.Email, 120, emptyAsNull: true);
        command.AddText("@Address", customer.Address, 200, emptyAsNull: true);
        command.AddBool("@IsMember", customer.IsMember);
    }

    /// <summary>Convierte el registro actual del lector en una entidad.</summary>
    private static Customer Map(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(reader.GetOrdinal("CustomerId")),
        FullName = reader.GetString(reader.GetOrdinal("FullName")),
        Phone = reader.GetString(reader.GetOrdinal("Phone")),
        Email = reader.GetStringOrEmpty("Email"),
        Address = reader.GetStringOrEmpty("Address"),
        IsMember = reader.GetBoolean(reader.GetOrdinal("IsMember")),
        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
        VehicleCount = reader.GetInt32(reader.GetOrdinal("VehicleCount"))
    };
}

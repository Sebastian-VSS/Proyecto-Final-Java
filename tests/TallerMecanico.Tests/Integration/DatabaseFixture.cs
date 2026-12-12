using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using TallerMecanico.Data;
using TallerMecanico.Data.Repositories;
using TallerMecanico.Domain.Entities;

namespace TallerMecanico.Tests.Integration;

/// <summary>
/// Crea una base de datos de pruebas (<c>TallerMecanicoDB_Tests</c>) ejecutando el MISMO script
/// que se entrega con el proyecto, de modo que las pruebas también validan el script .sql.
/// </summary>
/// <remarks>
/// Servidor predeterminado: LocalDB. Para usar otro servidor defina la variable de entorno
/// <c>TALLER_TEST_SERVER</c>, por ejemplo <c>.\SQLEXPRESS</c>.
/// </remarks>
public sealed partial class DatabaseFixture : IAsyncLifetime
{
    /// <summary>Nombre de la base de datos exclusiva para pruebas.</summary>
    public const string DatabaseName = "TallerMecanicoDB_Tests";

    /// <summary>Servidor de pruebas: la variable TALLER_TEST_SERVER o, si no existe, LocalDB.</summary>
    private readonly string _server =
        Environment.GetEnvironmentVariable("TALLER_TEST_SERVER") is { Length: > 0 } server ? server : @"(localdb)\MSSQLLocalDB";

    /// <summary>Cadena de conexión a la base de pruebas.</summary>
    public string ConnectionString => BuildConnectionString(DatabaseName);

    /// <summary>Fábrica de conexiones lista para los repositorios.</summary>
    public SqlConnectionFactory ConnectionFactory => new(ConnectionString);

    /// <summary>Ejecuta el script de creación sustituyendo el nombre de la base de datos.</summary>
    public async Task InitializeAsync()
    {
        string scriptPath = Path.Combine(AppContext.BaseDirectory, "TallerMecanicoDB.sql");
        string script = (await File.ReadAllTextAsync(scriptPath)).Replace("TallerMecanicoDB", DatabaseName, StringComparison.Ordinal);

        using SqlConnection connection = new(BuildConnectionString("master"));
        await connection.OpenAsync();

        // SqlCommand no entiende el separador "GO" de sqlcmd/SSMS: se divide el script en lotes.
        foreach (string batch in GoSeparator().Split(script).Where(b => !string.IsNullOrWhiteSpace(b)))
        {
            using SqlCommand command = new(batch, connection) { CommandTimeout = 120 };
            await command.ExecuteNonQueryAsync();
        }
    }

    /// <summary>La base de pruebas se conserva para poder inspeccionarla después de la ejecución.</summary>
    public Task DisposeAsync()
    {
        SqlConnection.ClearAllPools();
        return Task.CompletedTask;
    }

    /// <summary>Ejecuta una consulta escalar directa (para verificar resultados).</summary>
    public async Task<T> ScalarAsync<T>(string sql, params (string Name, object Value)[] parameters)
    {
        using SqlConnection connection = await ConnectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        foreach ((string name, object value) in parameters)
        {
            command.Parameters.AddWithValue(name, value);
        }

        return (T)(await command.ExecuteScalarAsync())!;
    }

    /// <summary>Genera una cadena de dígitos única para que cada prueba use datos propios.</summary>
    /// <param name="length">Longitud deseada.</param>
    /// <returns>Dígitos aleatorios.</returns>
    public static string Unique(int length) =>
        string.Concat(Guid.NewGuid().ToString("N").Where(char.IsDigit)).PadRight(length, '7')[..length];

    /// <summary>Registra un cliente nuevo con un vehículo (datos de apoyo para varias pruebas).</summary>
    /// <returns>El cliente y su vehículo ya guardados.</returns>
    public async Task<(Customer Customer, Vehicle Vehicle)> CreateCustomerWithVehicleAsync()
    {
        Customer customer = new() { FullName = "Cliente Prueba " + Unique(4), Phone = Unique(10), Email = "prueba@correo.com" };
        await new CustomerRepository(ConnectionFactory).InsertAsync(customer);
        Vehicle vehicle = new() { CustomerId = customer.Id, Plate = "T" + Unique(6), Make = "Nissan", Model = "Versa", Year = 2020 };
        await new VehicleRepository(ConnectionFactory).InsertAsync(vehicle);
        return (customer, vehicle);
    }

    /// <summary>Arma la cadena de conexión con autenticación de Windows para la base indicada.</summary>
    private string BuildConnectionString(string database) => new SqlConnectionStringBuilder
    {
        DataSource = _server,
        InitialCatalog = database,
        IntegratedSecurity = true,
        TrustServerCertificate = true,
        ConnectTimeout = 60
    }.ConnectionString;

    /// <summary>Línea que solo contiene GO: separa los lotes del script SQL.</summary>
    [GeneratedRegex(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex GoSeparator();
}

/// <summary>
/// Colección que comparte una sola base de datos y ejecuta sus pruebas en serie.
/// </summary>
[CollectionDefinition(Name)]
public sealed class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    /// <summary>Nombre de la colección.</summary>
    public const string Name = "SQL Server";
}

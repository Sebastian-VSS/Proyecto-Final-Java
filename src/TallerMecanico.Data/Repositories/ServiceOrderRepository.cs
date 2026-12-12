using Microsoft.Data.SqlClient;
using TallerMecanico.Domain.Abstractions;
using TallerMecanico.Domain.Entities;
using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.ValueObjects;

namespace TallerMecanico.Data.Repositories;

/// <summary>
/// Repositorio ADO.NET de órdenes de servicio y sus renglones.
/// </summary>
public sealed class ServiceOrderRepository : IServiceOrderRepository
{
    /// <summary>Consulta base de órdenes, unida con los nombres del cliente, el vehículo y el técnico.</summary>
    private const string SelectOrders = """
        SELECT o.ServiceOrderId, o.CustomerId, o.VehicleId, o.TechnicianId, o.ScheduledStart, o.ScheduledEnd,
               o.Diagnosis, o.ServiceType, o.Status, o.Subtotal, o.DiscountAmount, o.SurchargeAmount,
               o.TaxAmount, o.Total, o.CreatedAt, o.ClosedAt,
               c.FullName AS CustomerName, c.IsMember,
               CONCAT(v.Plate, N' - ', v.Make, N' ', v.Model, N' ', v.[Year]) AS VehicleDescription,
               t.FullName AS TechnicianName
        FROM dbo.ServiceOrders o
        JOIN dbo.Customers c   ON c.CustomerId = o.CustomerId
        JOIN dbo.Vehicles v    ON v.VehicleId = o.VehicleId
        JOIN dbo.Technicians t ON t.TechnicianId = o.TechnicianId
        """;

    /// <summary>Fábrica que crea las conexiones a SQL Server.</summary>
    private readonly SqlConnectionFactory _connectionFactory;

    /// <summary>
    /// Crea el repositorio.
    /// </summary>
    /// <param name="connectionFactory">Fábrica de conexiones.</param>
    public ServiceOrderRepository(SqlConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

    /// <inheritdoc />
    public async Task<ServiceOrder?> GetByIdAsync(int id)
    {
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        ServiceOrder? order;
        using (SqlCommand command = new(SelectOrders + " WHERE o.ServiceOrderId = @Id;", connection))
        {
            command.AddInt("@Id", id);
            using SqlDataReader reader = await command.ExecuteReaderAsync();
            order = await reader.ReadAsync() ? MapOrder(reader) : null;
        }

        if (order is null)
        {
            return null;
        }

        const string linesSql = """
            SELECT l.ServiceOrderLineId, l.ServiceOrderId, l.CatalogItemId, c.Code, l.Description, l.ItemType, l.Quantity, l.UnitPrice
            FROM dbo.ServiceOrderLines l
            JOIN dbo.CatalogItems c ON c.CatalogItemId = l.CatalogItemId
            WHERE l.ServiceOrderId = @Id
            ORDER BY l.ServiceOrderLineId;
            """;

        using SqlCommand linesCommand = new(linesSql, connection);
        linesCommand.AddInt("@Id", id);
        using SqlDataReader linesReader = await linesCommand.ExecuteReaderAsync();
        while (await linesReader.ReadAsync())
        {
            order.AddLine(new ServiceOrderLine
            {
                Id = linesReader.GetInt32(0),
                ServiceOrderId = linesReader.GetInt32(1),
                CatalogItemId = linesReader.GetInt32(2),
                Code = linesReader.GetString(3),
                Description = linesReader.GetString(4),
                ItemType = (CatalogItemType)linesReader.GetByte(5),
                Quantity = linesReader.GetDecimal(6),
                UnitPrice = linesReader.GetDecimal(7)
            });
        }

        return order;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ServiceOrder>> GetByScheduleRangeAsync(DateTime from, DateTime to, params OrderStatus[] statuses)
    {
        // Los estatus se pasan como texto "1,2" y se filtran con STRING_SPLIT para mantener la consulta parametrizada.
        const string sql = SelectOrders + """

            WHERE o.ScheduledStart >= @From AND o.ScheduledStart < @To
              AND (@Statuses = N'' OR o.Status IN (SELECT CAST(value AS TINYINT) FROM STRING_SPLIT(@Statuses, ',')))
            ORDER BY o.ScheduledStart;
            """;

        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        command.AddDateTime("@From", from);
        command.AddDateTime("@To", to);
        command.AddText("@Statuses", string.Join(',', statuses.Select(s => (byte)s)), 20);
        return await ReadOrdersAsync(command);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ServiceOrder>> GetOpenAsync()
    {
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(SelectOrders + " WHERE o.Status IN (@Pending, @InProgress) ORDER BY o.ScheduledStart;", connection);
        command.AddByte("@Pending", (byte)OrderStatus.Pending);
        command.AddByte("@InProgress", (byte)OrderStatus.InProgress);
        return await ReadOrdersAsync(command);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ServiceOrder>> GetClosedAsync(DateTime from, DateTime to)
    {
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(
            SelectOrders + " WHERE o.Status = @Completed AND o.ClosedAt >= @From AND o.ClosedAt < @To ORDER BY o.ClosedAt;",
            connection);
        command.AddByte("@Completed", (byte)OrderStatus.Completed);
        command.AddDateTime("@From", from);
        command.AddDateTime("@To", to);
        return await ReadOrdersAsync(command);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ScheduledSlot>> GetTechnicianSlotsAsync(int technicianId, DateOnly day, int excludeOrderId)
    {
        // Trae todas las citas no canceladas que tocan el día (incluye citas que cruzan la medianoche).
        const string sql = """
            SELECT ServiceOrderId, ScheduledStart, ScheduledEnd
            FROM dbo.ServiceOrders
            WHERE TechnicianId = @TechnicianId
              AND Status <> @Cancelled
              AND ServiceOrderId <> @ExcludeId
              AND ScheduledStart < @DayEnd
              AND ScheduledEnd > @DayStart
            ORDER BY ScheduledStart;
            """;

        DateTime dayStart = day.ToDateTime(TimeOnly.MinValue);
        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlCommand command = new(sql, connection);
        command.AddInt("@TechnicianId", technicianId);
        command.AddByte("@Cancelled", (byte)OrderStatus.Cancelled);
        command.AddInt("@ExcludeId", excludeOrderId);
        command.AddDateTime("@DayStart", dayStart);
        command.AddDateTime("@DayEnd", dayStart.AddDays(1));

        List<ScheduledSlot> slots = [];
        using SqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            slots.Add(new ScheduledSlot(reader.GetInt32(0), new TimeSlot(reader.GetDateTime(1), reader.GetDateTime(2))));
        }

        return slots;
    }

    /// <inheritdoc />
    public async Task<int> InsertAsync(ServiceOrder order)
    {
        const string sql = """
            INSERT INTO dbo.ServiceOrders
                (CustomerId, VehicleId, TechnicianId, ScheduledStart, ScheduledEnd, Diagnosis, ServiceType, Status,
                 Subtotal, DiscountAmount, SurchargeAmount, TaxAmount, Total, CreatedAt, ClosedAt)
            OUTPUT INSERTED.ServiceOrderId
            VALUES
                (@CustomerId, @VehicleId, @TechnicianId, @ScheduledStart, @ScheduledEnd, @Diagnosis, @ServiceType, @Status,
                 @Subtotal, @DiscountAmount, @SurchargeAmount, @TaxAmount, @Total, @CreatedAt, @ClosedAt);
            """;

        using SqlConnection connection = await _connectionFactory.OpenAsync();

        // Encabezado y renglones forman una unidad: se guardan juntos o no se guarda nada.
        using SqlTransaction transaction = connection.BeginTransaction();
        try
        {
            using (SqlCommand command = new(sql, connection, transaction))
            {
                AddOrderParameters(command, order);
                command.AddDateTime("@CreatedAt", order.CreatedAt);
                order.Id = (int)(await command.ExecuteScalarAsync())!;
            }

            await InsertLinesAsync(order, connection, transaction);
            await transaction.CommitAsync();
            return order.Id;
        }
        catch
        {
            await transaction.RollbackAsync();
            order.Id = 0;
            throw;
        }
    }

    /// <inheritdoc />
    public async Task UpdateAsync(ServiceOrder order)
    {
        const string sql = """
            UPDATE dbo.ServiceOrders
            SET CustomerId = @CustomerId, VehicleId = @VehicleId, TechnicianId = @TechnicianId,
                ScheduledStart = @ScheduledStart, ScheduledEnd = @ScheduledEnd, Diagnosis = @Diagnosis,
                ServiceType = @ServiceType, Status = @Status, Subtotal = @Subtotal, DiscountAmount = @DiscountAmount,
                SurchargeAmount = @SurchargeAmount, TaxAmount = @TaxAmount, Total = @Total, ClosedAt = @ClosedAt
            WHERE ServiceOrderId = @Id;

            DELETE FROM dbo.ServiceOrderLines WHERE ServiceOrderId = @Id;
            """;

        using SqlConnection connection = await _connectionFactory.OpenAsync();
        using SqlTransaction transaction = connection.BeginTransaction();
        try
        {
            using (SqlCommand command = new(sql, connection, transaction))
            {
                AddOrderParameters(command, order);
                command.AddInt("@Id", order.Id);
                await command.ExecuteNonQueryAsync();
            }

            await InsertLinesAsync(order, connection, transaction);
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>Inserta los renglones de la orden dentro de la transacción activa.</summary>
    private static async Task InsertLinesAsync(ServiceOrder order, SqlConnection connection, SqlTransaction transaction)
    {
        const string sql = """
            INSERT INTO dbo.ServiceOrderLines (ServiceOrderId, CatalogItemId, Description, ItemType, Quantity, UnitPrice)
            OUTPUT INSERTED.ServiceOrderLineId
            VALUES (@OrderId, @CatalogItemId, @Description, @ItemType, @Quantity, @UnitPrice);
            """;

        foreach (ServiceOrderLine line in order.Lines)
        {
            using SqlCommand command = new(sql, connection, transaction);
            command.AddInt("@OrderId", order.Id);
            command.AddInt("@CatalogItemId", line.CatalogItemId);
            command.AddText("@Description", line.Description, 200);
            command.AddByte("@ItemType", (byte)line.ItemType);
            command.AddDecimal("@Quantity", line.Quantity, 10, 2);
            command.AddDecimal("@UnitPrice", line.UnitPrice);
            line.Id = (int)(await command.ExecuteScalarAsync())!;
            line.ServiceOrderId = order.Id;
        }
    }

    /// <summary>Agrega los parámetros comunes del encabezado.</summary>
    private static void AddOrderParameters(SqlCommand command, ServiceOrder order)
    {
        command.AddInt("@CustomerId", order.CustomerId);
        command.AddInt("@VehicleId", order.VehicleId);
        command.AddInt("@TechnicianId", order.TechnicianId);
        command.AddDateTime("@ScheduledStart", order.ScheduledStart);
        command.AddDateTime("@ScheduledEnd", order.ScheduledEnd);
        command.AddText("@Diagnosis", order.Diagnosis, 1000);
        command.AddByte("@ServiceType", (byte)order.ServiceType);
        command.AddByte("@Status", (byte)order.Status);
        command.AddDecimal("@Subtotal", order.Subtotal);
        command.AddDecimal("@DiscountAmount", order.DiscountAmount);
        command.AddDecimal("@SurchargeAmount", order.SurchargeAmount);
        command.AddDecimal("@TaxAmount", order.TaxAmount);
        command.AddDecimal("@Total", order.Total);
        command.AddDateTime("@ClosedAt", order.ClosedAt);
    }

    /// <summary>Ejecuta el comando y convierte cada registro en una orden (sin renglones).</summary>
    private static async Task<IReadOnlyList<ServiceOrder>> ReadOrdersAsync(SqlCommand command)
    {
        List<ServiceOrder> orders = [];
        using SqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            orders.Add(MapOrder(reader));
        }

        return orders;
    }

    /// <summary>Convierte el registro actual del lector en una orden.</summary>
    private static ServiceOrder MapOrder(SqlDataReader reader)
    {
        ServiceOrder order = new()
        {
            Id = reader.GetInt32(reader.GetOrdinal("ServiceOrderId")),
            CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
            VehicleId = reader.GetInt32(reader.GetOrdinal("VehicleId")),
            TechnicianId = reader.GetInt32(reader.GetOrdinal("TechnicianId")),
            ScheduledStart = reader.GetDateTime(reader.GetOrdinal("ScheduledStart")),
            ScheduledEnd = reader.GetDateTime(reader.GetOrdinal("ScheduledEnd")),
            Diagnosis = reader.GetString(reader.GetOrdinal("Diagnosis")),
            ServiceType = (ServiceType)reader.GetByte(reader.GetOrdinal("ServiceType")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
            CustomerIsMember = reader.GetBoolean(reader.GetOrdinal("IsMember")),
            VehicleDescription = reader.GetString(reader.GetOrdinal("VehicleDescription")),
            TechnicianName = reader.GetString(reader.GetOrdinal("TechnicianName"))
        };

        decimal subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal"));
        decimal discount = reader.GetDecimal(reader.GetOrdinal("DiscountAmount"));
        decimal surcharge = reader.GetDecimal(reader.GetOrdinal("SurchargeAmount"));
        decimal tax = reader.GetDecimal(reader.GetOrdinal("TaxAmount"));

        order.RestorePersistedState(
            (OrderStatus)reader.GetByte(reader.GetOrdinal("Status")),
            reader.GetNullableDateTime("ClosedAt"),
            new CostBreakdown(subtotal, discount, surcharge, tax, []));

        return order;
    }
}

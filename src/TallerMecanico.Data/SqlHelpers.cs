using System.Data;
using Microsoft.Data.SqlClient;

namespace TallerMecanico.Data;

/// <summary>
/// Métodos de extensión para crear parámetros tipados (prevención de inyección SQL)
/// y leer columnas que admiten <c>NULL</c>.
/// </summary>
internal static class SqlHelpers
{
    /// <summary>
    /// Agrega un parámetro NVARCHAR; las cadenas vacías se guardan como <c>NULL</c> si <paramref name="emptyAsNull"/> es verdadero.
    /// </summary>
    /// <param name="command">Comando destino.</param>
    /// <param name="name">Nombre del parámetro (con @).</param>
    /// <param name="value">Valor.</param>
    /// <param name="size">Longitud máxima de la columna.</param>
    /// <param name="emptyAsNull">Convertir cadena vacía en <c>NULL</c>.</param>
    public static void AddText(this SqlCommand command, string name, string? value, int size, bool emptyAsNull = false)
    {
        SqlParameter parameter = command.Parameters.Add(name, SqlDbType.NVarChar, size);
        parameter.Value = emptyAsNull && string.IsNullOrWhiteSpace(value) ? DBNull.Value : (object)(value ?? string.Empty);
    }

    /// <summary>Agrega un parámetro INT.</summary>
    /// <param name="command">Comando destino.</param>
    /// <param name="name">Nombre del parámetro.</param>
    /// <param name="value">Valor.</param>
    public static void AddInt(this SqlCommand command, string name, int value) =>
        command.Parameters.Add(name, SqlDbType.Int).Value = value;

    /// <summary>Agrega un parámetro TINYINT (usado para enumeraciones).</summary>
    /// <param name="command">Comando destino.</param>
    /// <param name="name">Nombre del parámetro.</param>
    /// <param name="value">Valor.</param>
    public static void AddByte(this SqlCommand command, string name, byte value) =>
        command.Parameters.Add(name, SqlDbType.TinyInt).Value = value;

    /// <summary>Agrega un parámetro BIT.</summary>
    /// <param name="command">Comando destino.</param>
    /// <param name="name">Nombre del parámetro.</param>
    /// <param name="value">Valor.</param>
    public static void AddBool(this SqlCommand command, string name, bool value) =>
        command.Parameters.Add(name, SqlDbType.Bit).Value = value;

    /// <summary>Agrega un parámetro DECIMAL con precisión y escala.</summary>
    /// <param name="command">Comando destino.</param>
    /// <param name="name">Nombre del parámetro.</param>
    /// <param name="value">Valor.</param>
    /// <param name="precision">Precisión total.</param>
    /// <param name="scale">Decimales.</param>
    public static void AddDecimal(this SqlCommand command, string name, decimal value, byte precision = 12, byte scale = 2)
    {
        SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = precision;
        parameter.Scale = scale;
        parameter.Value = value;
    }

    /// <summary>Agrega un parámetro DATETIME2 (acepta <c>null</c>).</summary>
    /// <param name="command">Comando destino.</param>
    /// <param name="name">Nombre del parámetro.</param>
    /// <param name="value">Valor.</param>
    public static void AddDateTime(this SqlCommand command, string name, DateTime? value) =>
        command.Parameters.Add(name, SqlDbType.DateTime2).Value = value.HasValue ? value.Value : DBNull.Value;

    /// <summary>
    /// Convierte el texto de búsqueda en un patrón LIKE seguro, escapando los comodines
    /// <c>%</c>, <c>_</c> y <c>[</c> que el usuario pudiera escribir.
    /// </summary>
    /// <param name="term">Texto capturado.</param>
    /// <returns>Patrón <c>%texto%</c>.</returns>
    public static string ToLikePattern(string term)
    {
        string escaped = term.Trim()
            .Replace("[", "[[]", StringComparison.Ordinal)
            .Replace("%", "[%]", StringComparison.Ordinal)
            .Replace("_", "[_]", StringComparison.Ordinal);
        return $"%{escaped}%";
    }

    /// <summary>Lee una columna de texto que admite <c>NULL</c>.</summary>
    /// <param name="reader">Lector.</param>
    /// <param name="column">Nombre de la columna.</param>
    /// <returns>El texto o cadena vacía.</returns>
    public static string GetStringOrEmpty(this SqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
    }

    /// <summary>Lee una columna de fecha que admite <c>NULL</c>.</summary>
    /// <param name="reader">Lector.</param>
    /// <param name="column">Nombre de la columna.</param>
    /// <returns>La fecha o <c>null</c>.</returns>
    public static DateTime? GetNullableDateTime(this SqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
    }
}

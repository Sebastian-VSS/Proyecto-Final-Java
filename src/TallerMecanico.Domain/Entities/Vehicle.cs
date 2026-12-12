using TallerMecanico.Domain.Common;

namespace TallerMecanico.Domain.Entities;

/// <summary>
/// Vehículo (sujeto de atención) que pertenece a un cliente.
/// </summary>
public sealed class Vehicle : EntityBase
{
    /// <summary>Valor interno de <see cref="Plate"/>.</summary>
    private string _plate = string.Empty;
    /// <summary>Valor interno de <see cref="Vin"/>.</summary>
    private string _vin = string.Empty;

    /// <summary>
    /// Identificador del cliente propietario (llave foránea).
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Placas del vehículo. Se normalizan a mayúsculas y sin espacios.
    /// </summary>
    public string Plate
    {
        get => _plate;
        set => _plate = (value ?? string.Empty).Trim().Replace(" ", string.Empty).ToUpperInvariant();
    }

    /// <summary>
    /// Marca (Nissan, Ford, Chevrolet...).
    /// </summary>
    public string Make { get; set; } = string.Empty;

    /// <summary>
    /// Modelo (Versa, Ranger, Aveo...).
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Año modelo.
    /// </summary>
    public int Year { get; set; } = DateTime.Today.Year;

    /// <summary>
    /// Número de identificación vehicular de 17 caracteres (opcional).
    /// </summary>
    public string Vin
    {
        get => _vin;
        set => _vin = (value ?? string.Empty).Trim().ToUpperInvariant();
    }

    /// <summary>
    /// Color del vehículo (opcional).
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Indica si el vehículo está activo (baja lógica cuando es <c>false</c>).
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Descripción corta para combos y reportes: "ABC1234 - Nissan Versa 2019".
    /// </summary>
    public string DisplayName => $"{Plate} - {Make} {Model} {Year}".Trim();

    /// <summary>
    /// Texto que se muestra en listas y combos.
    /// </summary>
    /// <returns>La descripción corta del vehículo.</returns>
    public override string ToString() => DisplayName;
}

using TallerMecanico.Domain.Common;

namespace TallerMecanico.Domain.Entities;

/// <summary>
/// Cliente del taller: propietario de uno o varios vehículos.
/// </summary>
public sealed class Customer : Person
{
    /// <summary>Valor interno de <see cref="Email"/>.</summary>
    private string _email = string.Empty;
    /// <summary>Valor interno de <see cref="Address"/>.</summary>
    private string _address = string.Empty;

    /// <summary>
    /// Correo electrónico (opcional). Se normaliza a minúsculas.
    /// </summary>
    public string Email
    {
        get => _email;
        set => _email = (value ?? string.Empty).Trim().ToLowerInvariant();
    }

    /// <summary>
    /// Domicilio del cliente (opcional).
    /// </summary>
    public string Address
    {
        get => _address;
        set => _address = (value ?? string.Empty).Trim();
    }

    /// <summary>
    /// Indica si el cliente tiene membresía; recibe un descuento adicional
    /// configurado en <c>appsettings.json</c>.
    /// </summary>
    public bool IsMember { get; set; }

    /// <summary>
    /// Fecha de alta del cliente.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Número de vehículos activos (dato calculado por la consulta, solo lectura en UI).
    /// </summary>
    public int VehicleCount { get; set; }
}

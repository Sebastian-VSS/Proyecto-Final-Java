namespace TallerMecanico.Domain.Common;

/// <summary>
/// Clase base abstracta para las personas que participan en el negocio
/// (clientes y técnicos). Agrupa los datos de contacto comunes.
/// </summary>
public abstract class Person : EntityBase
{
    /// <summary>Valor interno de <see cref="FullName"/>.</summary>
    private string _fullName = string.Empty;
    /// <summary>Valor interno de <see cref="Phone"/>.</summary>
    private string _phone = string.Empty;

    /// <summary>
    /// Nombre completo de la persona. Se almacena sin espacios sobrantes.
    /// </summary>
    public string FullName
    {
        get => _fullName;
        set => _fullName = (value ?? string.Empty).Trim();
    }

    /// <summary>
    /// Teléfono de contacto. Se almacena sin espacios sobrantes.
    /// </summary>
    public string Phone
    {
        get => _phone;
        set => _phone = (value ?? string.Empty).Trim();
    }

    /// <summary>
    /// Indica si el registro está activo (baja lógica cuando es <c>false</c>).
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Texto que se muestra en listas y combos.
    /// </summary>
    /// <returns>El nombre completo.</returns>
    public override string ToString() => FullName;
}

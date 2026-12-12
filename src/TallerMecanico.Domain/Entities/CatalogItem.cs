using TallerMecanico.Domain.Common;
using TallerMecanico.Domain.Enums;

namespace TallerMecanico.Domain.Entities;

/// <summary>
/// Elemento del catálogo: un servicio de mano de obra o una refacción/insumo.
/// </summary>
public sealed class CatalogItem : EntityBase
{
    /// <summary>Valor interno de <see cref="Code"/>.</summary>
    private string _code = string.Empty;
    /// <summary>Valor interno de <see cref="UnitPrice"/>.</summary>
    private decimal _unitPrice;

    /// <summary>
    /// Código único del elemento (clave de negocio usada en la importación CSV).
    /// </summary>
    public string Code
    {
        get => _code;
        set => _code = (value ?? string.Empty).Trim().ToUpperInvariant();
    }

    /// <summary>
    /// Descripción del servicio o refacción.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Mano de obra o refacción.
    /// </summary>
    public CatalogItemType ItemType { get; set; } = CatalogItemType.Part;

    /// <summary>
    /// Precio unitario antes de impuestos. No puede ser negativo.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Si se asigna un valor negativo.</exception>
    public decimal UnitPrice
    {
        get => _unitPrice;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _unitPrice = value;
        }
    }

    /// <summary>
    /// Existencia en almacén (para mano de obra normalmente es 0).
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// Indica si el elemento está disponible para nuevas órdenes.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Fecha de la última actualización (alta o cambio de precio).
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Texto que se muestra en combos: "FIL-001 - Filtro de aceite".
    /// </summary>
    /// <returns>Código y descripción.</returns>
    public override string ToString() => $"{Code} - {Description}";
}

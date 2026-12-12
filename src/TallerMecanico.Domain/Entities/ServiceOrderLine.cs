using TallerMecanico.Domain.Common;
using TallerMecanico.Domain.Enums;

namespace TallerMecanico.Domain.Entities;

/// <summary>
/// Renglón de una orden de servicio: un servicio o refacción aplicada con su cantidad y precio.
/// El precio se copia del catálogo al momento de agregarlo para conservar el histórico.
/// </summary>
public sealed class ServiceOrderLine : EntityBase
{
    /// <summary>Valor interno de <see cref="Quantity"/>.</summary>
    private decimal _quantity = 1;

    /// <summary>
    /// Orden a la que pertenece el renglón.
    /// </summary>
    public int ServiceOrderId { get; set; }

    /// <summary>
    /// Elemento del catálogo aplicado.
    /// </summary>
    public int CatalogItemId { get; set; }

    /// <summary>
    /// Código del elemento del catálogo (copiado para mostrarlo en la UI).
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Descripción del servicio o refacción.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Mano de obra o refacción (determina reglas de garantía y descuentos por volumen).
    /// </summary>
    public CatalogItemType ItemType { get; set; }

    /// <summary>
    /// Cantidad aplicada. Debe ser mayor que cero.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Si la cantidad es cero o negativa.</exception>
    public decimal Quantity
    {
        get => _quantity;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _quantity = value;
        }
    }

    /// <summary>
    /// Precio unitario al momento de crear el renglón.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Importe del renglón (cantidad × precio) redondeado a 2 decimales.
    /// </summary>
    public decimal LineTotal => Math.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Crea un renglón a partir de un elemento del catálogo.
    /// </summary>
    /// <param name="item">Elemento del catálogo.</param>
    /// <param name="quantity">Cantidad a aplicar.</param>
    /// <returns>El nuevo renglón con el precio vigente del catálogo.</returns>
    public static ServiceOrderLine FromCatalogItem(CatalogItem item, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new ServiceOrderLine
        {
            CatalogItemId = item.Id,
            Code = item.Code,
            Description = item.Description,
            ItemType = item.ItemType,
            UnitPrice = item.UnitPrice,
            Quantity = quantity
        };
    }
}

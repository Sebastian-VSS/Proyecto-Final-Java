namespace TallerMecanico.Domain.Enums;

/// <summary>
/// Estatus del ciclo de vida de una orden de servicio.
/// Los valores numéricos se guardan en la columna <c>Status</c> (TINYINT).
/// </summary>
public enum OrderStatus : byte
{
    /// <summary>Orden agendada que aún no inicia.</summary>
    Pending = 1,

    /// <summary>El técnico está trabajando en el vehículo.</summary>
    InProgress = 2,

    /// <summary>Trabajo terminado y cobrado. Estado final.</summary>
    Completed = 3,

    /// <summary>Orden cancelada. Estado final.</summary>
    Cancelled = 4
}

/// <summary>
/// Tipo de servicio contratado. Determina la estrategia de cálculo de costo
/// (ver la jerarquía <c>ServicePricingStrategy</c> en la capa de servicios).
/// </summary>
public enum ServiceType : byte
{
    /// <summary>Servicio normal con descuentos por volumen y membresía.</summary>
    Standard = 1,

    /// <summary>Servicio urgente: recargo por prioridad y por horario extendido.</summary>
    Express = 2,

    /// <summary>Servicio cubierto por garantía: la mano de obra y parte de las refacciones no se cobran.</summary>
    Warranty = 3
}

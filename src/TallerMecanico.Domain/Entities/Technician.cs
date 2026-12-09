using TallerMecanico.Domain.Common;

namespace TallerMecanico.Domain.Entities;

/// <summary>
/// Técnico / mecánico al que se le asignan órdenes de servicio.
/// Su agenda no puede tener intervalos traslapados.
/// </summary>
public sealed class Technician : Person
{
    /// <summary>
    /// Especialidad principal (Motor, Frenos, Eléctrico...).
    /// </summary>
    public string Specialty { get; set; } = string.Empty;
}

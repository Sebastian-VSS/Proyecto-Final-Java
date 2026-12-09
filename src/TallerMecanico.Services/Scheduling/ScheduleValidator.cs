using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.Settings;
using TallerMecanico.Domain.Validation;
using TallerMecanico.Domain.ValueObjects;

namespace TallerMecanico.Services.Scheduling;

/// <summary>
/// RETO LÓGICO 1 — Algoritmo de validación de no-solapamiento de agenda.
/// <para>
/// Dado un intervalo candidato [S, E) y las citas existentes del técnico en ese día,
/// determina si existe algún intervalo [s, e) tal que S &lt; e y s &lt; E.
/// </para>
/// </summary>
public static class ScheduleValidator
{
    /// <summary>
    /// Busca la primera cita existente que se traslapa con el intervalo candidato.
    /// </summary>
    /// <remarks>
    /// Complejidad: O(n log n) por el ordenamiento y un recorrido lineal con salida temprana.
    /// <list type="number">
    /// <item>Se ordenan las citas por hora de inicio.</item>
    /// <item>Se recorren en orden; las que terminan antes (o justo cuando) empieza el candidato se ignoran.</item>
    /// <item>En cuanto aparece una cita que inicia en o después del fin del candidato, ninguna cita posterior
    /// puede traslaparse (todas inician aún más tarde), así que el recorrido se detiene.</item>
    /// <item>Cualquier otra cita cumple s &lt; E y e &gt; S, es decir, hay traslape.</item>
    /// </list>
    /// Los extremos que solo se tocan (10:00–11:00 y 11:00–12:00) no se consideran traslape.
    /// </remarks>
    /// <param name="candidate">Intervalo que se desea agendar.</param>
    /// <param name="existing">Citas ya registradas del técnico.</param>
    /// <returns>La cita en conflicto o <c>null</c> si el horario está libre.</returns>
    /// <exception cref="ArgumentException">Si el intervalo candidato no es válido (fin ≤ inicio).</exception>
    public static ScheduledSlot? FindConflict(TimeSlot candidate, IEnumerable<ScheduledSlot> existing)
    {
        ArgumentNullException.ThrowIfNull(existing);
        if (!candidate.IsValid)
        {
            throw new ArgumentException("The candidate slot must end after it starts.", nameof(candidate));
        }

        foreach (ScheduledSlot booked in existing.OrderBy(s => s.Slot.Start))
        {
            if (booked.Slot.Start >= candidate.End)
            {
                // Poda: a partir de aquí todas las citas inician después de que el candidato termina.
                break;
            }

            if (booked.Slot.End > candidate.Start)
            {
                // booked.Start < candidate.End (por la poda) y booked.End > candidate.Start => traslape.
                return booked;
            }
        }

        return null;
    }

    /// <summary>
    /// Devuelve todas las citas que se traslapan con el candidato (útil para mostrar el detalle al usuario).
    /// </summary>
    /// <param name="candidate">Intervalo que se desea agendar.</param>
    /// <param name="existing">Citas ya registradas.</param>
    /// <returns>Citas en conflicto ordenadas por inicio.</returns>
    public static IReadOnlyList<ScheduledSlot> FindAllConflicts(TimeSlot candidate, IEnumerable<ScheduledSlot> existing) =>
        existing.Where(s => s.Slot.Overlaps(candidate)).OrderBy(s => s.Slot.Start).ToList();

    /// <summary>
    /// Valida las reglas de horario que no dependen de la base de datos:
    /// fin posterior al inicio, horario de apertura/cierre (excepto servicio Express) y fecha no pasada para órdenes nuevas.
    /// </summary>
    /// <param name="candidate">Intervalo a validar.</param>
    /// <param name="serviceType">Tipo de servicio (Express puede salir del horario con recargo).</param>
    /// <param name="settings">Configuración con el horario del negocio.</param>
    /// <param name="isNewOrder">Si es una orden nueva (no se permite agendar en el pasado).</param>
    /// <param name="now">Fecha/hora actual.</param>
    /// <returns>Errores encontrados.</returns>
    public static ValidationResult ValidateBusinessRules(
        TimeSlot candidate, ServiceType serviceType, AppSettings settings, bool isNewOrder, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ValidationResult result = new();

        if (!candidate.IsValid)
        {
            return result.Add("ScheduledEnd", "Schedule_EndBeforeStart");
        }

        if (isNewOrder && candidate.Start < now.AddMinutes(-5))
        {
            result.Add("ScheduledStart", "Schedule_InPast");
        }

        if (serviceType != ServiceType.Express && !IsWithinBusinessHours(candidate, settings))
        {
            result.Add("ScheduledStart", "Schedule_OutsideHours",
                settings.OpeningTime.ToString("HH\\:mm"), settings.ClosingTime.ToString("HH\\:mm"));
        }

        return result;
    }

    /// <summary>
    /// Indica si el intervalo cae completo dentro del horario de apertura y cierre del mismo día.
    /// </summary>
    /// <param name="slot">Intervalo.</param>
    /// <param name="settings">Configuración con el horario.</param>
    /// <returns><c>true</c> si está dentro del horario.</returns>
    public static bool IsWithinBusinessHours(TimeSlot slot, AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return slot.Start.Date == slot.End.Date
            && TimeOnly.FromDateTime(slot.Start) >= settings.OpeningTime
            && TimeOnly.FromDateTime(slot.End) <= settings.ClosingTime;
    }
}

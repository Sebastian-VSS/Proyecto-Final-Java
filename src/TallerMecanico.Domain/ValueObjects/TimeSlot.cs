namespace TallerMecanico.Domain.ValueObjects;

/// <summary>
/// Intervalo de tiempo semiabierto [Start, End). Dos intervalos que solo se tocan
/// en un extremo (uno termina 10:00 y otro inicia 10:00) NO se traslapan.
/// </summary>
/// <param name="Start">Inicio del intervalo (incluido).</param>
/// <param name="End">Fin del intervalo (excluido).</param>
public readonly record struct TimeSlot(DateTime Start, DateTime End)
{
    /// <summary>
    /// Duración del intervalo.
    /// </summary>
    public TimeSpan Duration => End - Start;

    /// <summary>
    /// Un intervalo es válido cuando termina después de iniciar.
    /// </summary>
    public bool IsValid => End > Start;

    /// <summary>
    /// Determina si este intervalo se traslapa con otro.
    /// Regla clásica: A y B se traslapan si A.Start &lt; B.End y B.Start &lt; A.End.
    /// </summary>
    /// <param name="other">Intervalo con el que se compara.</param>
    /// <returns><c>true</c> si comparten al menos un instante.</returns>
    public bool Overlaps(TimeSlot other) => Start < other.End && other.Start < End;
}

/// <summary>
/// Cita ya registrada en la agenda de un técnico (usada por el validador de traslapes).
/// </summary>
/// <param name="ServiceOrderId">Orden a la que pertenece la cita.</param>
/// <param name="Slot">Intervalo ocupado.</param>
public sealed record ScheduledSlot(int ServiceOrderId, TimeSlot Slot);

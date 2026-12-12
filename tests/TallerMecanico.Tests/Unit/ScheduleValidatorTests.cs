using TallerMecanico.Domain.Enums;
using TallerMecanico.Domain.ValueObjects;
using TallerMecanico.Services.Scheduling;
using static TallerMecanico.Tests.TestData;

namespace TallerMecanico.Tests.Unit;

/// <summary>
/// Pruebas del Reto 1: algoritmo de no-solapamiento de agenda.
/// </summary>
public class ScheduleValidatorTests
{
    /// <summary>Agenda de ejemplo: citas de 9:00 a 10:00, de 12:00 a 13:30 y de 15:00 a 17:00.</summary>
    private static readonly ScheduledSlot[] _booked =
    [
        new(1, new TimeSlot(At(9), At(10))),
        new(2, new TimeSlot(At(12), At(13, 30))),
        new(3, new TimeSlot(At(15), At(17)))
    ];

    /// <summary>Con la agenda vacía no hay conflicto.</summary>
    [Fact]
    public void FindConflict_EmptyAgenda_ReturnsNull()
    {
        Assert.Null(ScheduleValidator.FindConflict(new TimeSlot(At(9), At(10)), []));
    }

    /// <summary>Un horario libre no tiene conflicto, aunque toque el extremo de otra cita.</summary>
    [Theory]
    [InlineData(10, 0, 12, 0)]   // Hueco exacto entre la cita 1 y la 2 (los extremos se tocan).
    [InlineData(8, 0, 9, 0)]     // Termina justo cuando inicia la cita 1.
    [InlineData(13, 30, 15, 0)]  // Entre la cita 2 y la 3.
    [InlineData(17, 0, 18, 0)]   // Después de la última.
    public void FindConflict_FreeSlot_ReturnsNull(int startHour, int startMinute, int endHour, int endMinute)
    {
        TimeSlot candidate = new(At(startHour, startMinute), At(endHour, endMinute));

        Assert.Null(ScheduleValidator.FindConflict(candidate, _booked));
    }

    /// <summary>Un horario que se encima devuelve la orden con la que choca.</summary>
    [Theory]
    [InlineData(8, 30, 9, 30, 1)]    // Traslapa el inicio de la cita 1.
    [InlineData(9, 45, 10, 30, 1)]   // Traslapa el final de la cita 1.
    [InlineData(12, 15, 13, 0, 2)]   // Contenido dentro de la cita 2.
    [InlineData(14, 0, 18, 0, 3)]    // Contiene por completo a la cita 3.
    [InlineData(15, 0, 17, 0, 3)]    // Idéntico a la cita 3.
    public void FindConflict_OverlappingSlot_ReturnsConflictingOrder(
        int startHour, int startMinute, int endHour, int endMinute, int expectedOrderId)
    {
        TimeSlot candidate = new(At(startHour, startMinute), At(endHour, endMinute));

        ScheduledSlot? conflict = ScheduleValidator.FindConflict(candidate, _booked);

        Assert.NotNull(conflict);
        Assert.Equal(expectedOrderId, conflict.ServiceOrderId);
    }

    /// <summary>El conflicto se detecta aunque la agenda venga desordenada.</summary>
    [Fact]
    public void FindConflict_UnsortedInput_StillDetectsConflict()
    {
        ScheduledSlot[] unsorted = [_booked[2], _booked[0], _booked[1]];

        ScheduledSlot? conflict = ScheduleValidator.FindConflict(new TimeSlot(At(12, 30), At(12, 45)), unsorted);

        Assert.Equal(2, conflict?.ServiceOrderId);
    }

    /// <summary>Si el horario cubre varias citas, devuelve la más temprana.</summary>
    [Fact]
    public void FindConflict_SpanningSeveralBookings_ReturnsEarliest()
    {
        ScheduledSlot? conflict = ScheduleValidator.FindConflict(new TimeSlot(At(8), At(18)), _booked);

        Assert.Equal(1, conflict?.ServiceOrderId);
        Assert.Equal(3, ScheduleValidator.FindAllConflicts(new TimeSlot(At(8), At(18)), _booked).Count);
    }

    /// <summary>Un horario que termina antes de empezar lanza una excepción.</summary>
    [Fact]
    public void FindConflict_InvalidCandidate_Throws()
    {
        Assert.Throws<ArgumentException>(() => ScheduleValidator.FindConflict(new TimeSlot(At(11), At(10)), _booked));
    }

    /// <summary>Un servicio estándar fuera del horario de apertura da error.</summary>
    [Fact]
    public void ValidateBusinessRules_StandardOutsideHours_ReturnsError()
    {
        var result = ScheduleValidator.ValidateBusinessRules(
            new TimeSlot(At(18), At(20)), ServiceType.Standard, Settings(), isNewOrder: false, now: Day);

        Assert.Contains(result.Errors, e => e.MessageKey == "Schedule_OutsideHours");
    }

    /// <summary>Un servicio Express sí puede quedar fuera del horario.</summary>
    [Fact]
    public void ValidateBusinessRules_ExpressOutsideHours_IsAllowed()
    {
        var result = ScheduleValidator.ValidateBusinessRules(
            new TimeSlot(At(18), At(20)), ServiceType.Express, Settings(), isNewOrder: false, now: Day);

        Assert.True(result.IsValid);
    }

    /// <summary>Una orden nueva no puede agendarse en el pasado.</summary>
    [Fact]
    public void ValidateBusinessRules_NewOrderInThePast_ReturnsError()
    {
        var result = ScheduleValidator.ValidateBusinessRules(
            new TimeSlot(At(9), At(10)), ServiceType.Standard, Settings(), isNewOrder: true, now: At(12));

        Assert.Contains(result.Errors, e => e.MessageKey == "Schedule_InPast");
    }

    /// <summary>Un fin anterior al inicio da error.</summary>
    [Fact]
    public void ValidateBusinessRules_EndBeforeStart_ReturnsError()
    {
        var result = ScheduleValidator.ValidateBusinessRules(
            new TimeSlot(At(10), At(9)), ServiceType.Standard, Settings(), isNewOrder: false, now: Day);

        Assert.Equal("Schedule_EndBeforeStart", Assert.Single(result.Errors).MessageKey);
    }
}

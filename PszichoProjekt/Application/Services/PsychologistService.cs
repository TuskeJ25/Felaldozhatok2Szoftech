using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Application.Models;
using PszichoProjekt.Domain.Entities;
using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Application.Services;

public sealed class PsychologistService : IPsychologistService
{
    private readonly IConsultationStore _store;
    private readonly IClock _clock;

    public PsychologistService(IConsultationStore store, IClock clock)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public IReadOnlyList<Specialty> GetActiveAssignedSpecialties(string psychologistId)
    {
        var psy = FindPsychologist(psychologistId);
        if (psy is null || !psy.IsActive)
            return [];

        return _store.Specialties
            .Where(s => s.IsActive && psy.SpecializationIds.Any(id => string.Equals(id, s.Id, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public IReadOnlyList<TimeSlot> GetPsychologistTimeSlots(string psychologistId)
    {
        var normalizedId = psychologistId?.Trim() ?? string.Empty;
        return _store.TimeSlots
            .Where(t => string.Equals(t.PsychologistId, normalizedId, StringComparison.OrdinalIgnoreCase))
            .OrderBy(t => t.StartTime)
            .ToList();
    }

    public IReadOnlyList<Booking> GetActiveBookingsForPsychologist(string psychologistId)
    {
        var slotIds = _store.TimeSlots
            .Where(t => string.Equals(t.PsychologistId, psychologistId?.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(t => t.Id)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return _store.Bookings
            .Where(b => slotIds.Contains(b.SlotId) && b.Status is BookingStatus.Booked or BookingStatus.Confirmed)
            .OrderBy(b => b.BookedAt)
            .ToList();
    }

    public OperationResult CreateTimeSlot(
        string slotId,
        string psychologistId,
        string specializationId,
        DateTime startTime,
        int durationMinutes,
        ConsultationType type,
        decimal price)
    {
        if (string.IsNullOrWhiteSpace(slotId))
            return new OperationResult(false, "Az idősáv azonosítója nem lehet üres.");

        var normalizedSlotId = slotId.Trim();
        if (_store.TimeSlots.Any(t => string.Equals(t.Id, normalizedSlotId, StringComparison.OrdinalIgnoreCase)))
            return new OperationResult(false, $"Már létezik idősáv '{normalizedSlotId}' azonosítóval.");

        var psy = FindPsychologist(psychologistId);
        if (psy is null)
            return new OperationResult(false, $"Nem található pszichológus: '{psychologistId}'.");

        if (!psy.IsActive)
            return new OperationResult(false, "Inaktív pszichológushoz nem hozható létre új idősáv.");

        var spec = _store.Specialties.FirstOrDefault(s => string.Equals(s.Id, specializationId?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (spec is null)
            return new OperationResult(false, $"Nem található szakterület: '{specializationId}'.");

        if (!spec.IsActive)
            return new OperationResult(false, "Inaktív szakterülethez nem hozható létre új idősáv.");

        bool isAssigned = psy.SpecializationIds.Any(id => string.Equals(id, spec.Id, StringComparison.OrdinalIgnoreCase));
        if (!isAssigned)
            return new OperationResult(false, $"A(z) '{spec.Name}' szakterület nincs hozzárendelve '{psy.Name}' pszichológushoz.");

        if (startTime < _clock.Now)
            return new OperationResult(false, "Új idősáv csak a jelenlegi vagy későbbi időpontra hozható létre.");

        if (durationMinutes <= 0)
            return new OperationResult(false, "Az időtartamnak pozitív percszámnak kell lennie.");

        if (price < 0)
            return new OperationResult(false, "Az ár nem lehet negatív.");

        var newEndTime = startTime.AddMinutes(durationMinutes);
        bool hasOverlap = _store.TimeSlots
            .Where(t => t.IsActive && string.Equals(t.PsychologistId, psy.Id, StringComparison.OrdinalIgnoreCase))
            .Any(existing => startTime < existing.EndTime && newEndTime > existing.StartTime);

        if (hasOverlap)
            return new OperationResult(false, "A megadott idősáv átfedésben van egy meglévő aktív idősávval.");

        var slot = new TimeSlot(
            normalizedSlotId,
            psy.Id,
            spec.Id,
            startTime,
            durationMinutes,
            type,
            price,
            isActive: true);

        _store.AddTimeSlot(slot);
        return new OperationResult(true, $"Új idősáv létrehozva ({slot.StartTime:yyyy-MM-dd HH:mm}).");
    }

    public OperationResult DeactivateTimeSlot(string psychologistId, string slotId)
    {
        var slot = _store.TimeSlots.FirstOrDefault(t => string.Equals(t.Id, slotId?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (slot is null)
            return new OperationResult(false, $"Nem található idősáv: '{slotId}'.");

        if (!string.Equals(slot.PsychologistId, psychologistId?.Trim(), StringComparison.OrdinalIgnoreCase))
            return new OperationResult(false, "Csak a saját idősávodat állíthatod inaktívra.");

        if (!slot.IsActive)
            return new OperationResult(true, "Az idősáv már inaktív.");

        slot.IsActive = false;
        return new OperationResult(true, $"A(z) '{slot.Id}' idősáv inaktívra állítva.");
    }

    public OperationResult CloseBookingAfterConsultation(
        string psychologistId,
        string bookingId,
        BookingStatus finalStatus)
    {
        if (finalStatus is not (BookingStatus.Completed or BookingStatus.NoShow))
            return new OperationResult(false, "A konzultáció lezárásához csak 'completed' vagy 'no_show' státusz adható meg.");

        var booking = _store.Bookings.FirstOrDefault(b => string.Equals(b.Id, bookingId?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (booking is null)
            return new OperationResult(false, $"Nem található foglalás: '{bookingId}'.");

        if (booking.Status is BookingStatus.Completed or BookingStatus.NoShow or BookingStatus.Cancelled)
            return new OperationResult(false, $"A foglalás jelenlegi státusza ('{booking.Status}') már nem módosítható.");

        var slot = _store.TimeSlots.FirstOrDefault(t => string.Equals(t.Id, booking.SlotId, StringComparison.OrdinalIgnoreCase));
        if (slot is null)
            return new OperationResult(false, "A foglaláshoz tartozó idősáv nem található.");

        if (!string.Equals(slot.PsychologistId, psychologistId?.Trim(), StringComparison.OrdinalIgnoreCase))
            return new OperationResult(false, "Csak a saját idősávodhoz tartozó foglalást zárhatod le.");

        if (_clock.Now <= slot.StartTime)
            return new OperationResult(false, "A foglalás csak a konzultáció időpontja után zárható le.");

        booking.Status = finalStatus;
        return new OperationResult(true, $"A(z) '{booking.Id}' foglalás státusza '{finalStatus}' lett.");
    }

    private Psychologist? FindPsychologist(string id) =>
        _store.Psychologists.FirstOrDefault(p => string.Equals(p.Id, id?.Trim(), StringComparison.OrdinalIgnoreCase));
}

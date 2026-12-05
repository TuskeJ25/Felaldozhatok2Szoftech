using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Application.Models;
using PszichoProjekt.Domain.Entities;
using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Application.Services;

public sealed class ClientService : IClientService
{
    private readonly IConsultationStore _store;
    private readonly IClock _clock;

    public ClientService(IConsultationStore store, IClock clock)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public IReadOnlyList<AvailableSlotItem> SearchAvailableSlots(
        string? specializationId,
        DateOnly? date,
        string? psychologistId)
    {
        var now = _clock.Now;
        var results = new List<AvailableSlotItem>();

        foreach (var slot in _store.TimeSlots)
        {
            if (!slot.IsActive || slot.StartTime <= now)
                continue;

            if (IsSlotBooked(slot.Id))
                continue;

            if (!string.IsNullOrWhiteSpace(psychologistId) &&
                !string.Equals(slot.PsychologistId, psychologistId.Trim(), StringComparison.OrdinalIgnoreCase))
                continue;

            if (!string.IsNullOrWhiteSpace(specializationId) &&
                !string.Equals(slot.SpecializationId, specializationId.Trim(), StringComparison.OrdinalIgnoreCase))
                continue;

            if (date.HasValue && DateOnly.FromDateTime(slot.StartTime) != date.Value)
                continue;

            var psy = _store.Psychologists.FirstOrDefault(p => string.Equals(p.Id, slot.PsychologistId, StringComparison.OrdinalIgnoreCase));
            var spec = _store.Specialties.FirstOrDefault(s => string.Equals(s.Id, slot.SpecializationId, StringComparison.OrdinalIgnoreCase));

            if (psy is null || !psy.IsActive || spec is null || !spec.IsActive)
                continue;

            results.Add(new AvailableSlotItem(
                slot.Id,
                psy.Id,
                psy.Name,
                spec.Id,
                spec.Name,
                slot.StartTime,
                slot.DurationMinutes,
                slot.Type,
                slot.Price));
        }

        return results.OrderBy(r => r.StartTime).ToList();
    }

    public OperationResult BookSlot(string bookingId, string clientId, string slotId)
    {
        var client = _store.Clients.FirstOrDefault(c => string.Equals(c.Id, clientId?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (client is null)
            return new OperationResult(false, $"Nem található kliens: '{clientId}'.");

        if (string.IsNullOrWhiteSpace(bookingId))
            return new OperationResult(false, "A foglalás azonosítója nem lehet üres.");

        var normalizedBookingId = bookingId.Trim();
        if (_store.Bookings.Any(b => string.Equals(b.Id, normalizedBookingId, StringComparison.OrdinalIgnoreCase)))
            return new OperationResult(false, $"Már létezik foglalás '{normalizedBookingId}' azonosítóval.");

        var slot = _store.TimeSlots.FirstOrDefault(t => string.Equals(t.Id, slotId?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (slot is null)
            return new OperationResult(false, $"Nem található idősáv: '{slotId}'.");

        var check = ValidateSlotBookable(slot, _clock.Now);
        if (!check.Success)
            return new OperationResult(false, check.Message);

        var booking = new Booking(
            normalizedBookingId,
            slot.Id,
            client.Id,
            _clock.Now,
            slot.Price,
            BookingStatus.Confirmed);

        _store.AddBooking(booking);
        return new OperationResult(true, $"Sikeres foglalás ({booking.Id}) a(z) {slot.StartTime:yyyy-MM-dd HH:mm} időpontra.");
    }

    public OperationResult CancelBooking(string clientId, string bookingId)
    {
        var booking = _store.Bookings.FirstOrDefault(b => string.Equals(b.Id, bookingId?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (booking is null)
            return new OperationResult(false, $"Nem található foglalás: '{bookingId}'.");

        if (!string.Equals(booking.ClientId, clientId?.Trim(), StringComparison.OrdinalIgnoreCase))
            return new OperationResult(false, "Csak a saját foglalásodat mondhatod le.");

        if (booking.Status is not (BookingStatus.Booked or BookingStatus.Confirmed))
            return new OperationResult(false, $"A(z) '{booking.Id}' foglalás jelenlegi státusza ('{booking.Status}') miatt nem mondható le.");

        var slot = _store.TimeSlots.FirstOrDefault(t => string.Equals(t.Id, booking.SlotId, StringComparison.OrdinalIgnoreCase));
        if (slot is null)
            return new OperationResult(false, "A foglaláshoz tartozó idősáv nem található.");

        var now = _clock.Now;
        var hoursUntilStart = (slot.StartTime - now).TotalHours;
        if (hoursUntilStart < 24.0)
            return new OperationResult(false, "A foglalás csak a konzultáció kezdete előtt legalább 24 órával mondható le.");

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = now;
        booking.CancelledWithinFreeWindow = true;

        // Várólista automatikus feldolgozása a jelentkezés időpontja (createdAt) szerint növekvő sorrendben
        var matchingEntries = _store.WaitingList
            .Where(w => w.Status == WaitingListStatus.Active && MatchesSlot(w, slot))
            .OrderBy(w => w.CreatedAt)
            .ToList();

        foreach (var entry in matchingEntries)
        {
            var slotCheck = ValidateSlotBookable(slot, now);
            if (!slotCheck.Success)
                break;

            var entryClient = _store.Clients.FirstOrDefault(c => string.Equals(c.Id, entry.ClientId, StringComparison.OrdinalIgnoreCase));
            if (entryClient is null)
                continue;

            var autoBookingId = $"BOOK-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
            var autoBooking = new Booking(
                autoBookingId,
                slot.Id,
                entryClient.Id,
                now,
                slot.Price,
                BookingStatus.Confirmed);

            _store.AddBooking(autoBooking);
            entry.Status = WaitingListStatus.Fulfilled;

            return new OperationResult(
                true,
                $"Foglalás lemondva. A felszabadult idősávot automatikusan '{entryClient.Name}' várólistás jelentkező kapta meg ({autoBooking.Id}).");
        }

        return new OperationResult(true, "A foglalás sikeresen lemondva; az idősáv ismét szabad.");
    }

    public OperationResult JoinWaitingList(
        string entryId,
        string clientId,
        string? psychologistId,
        string? specializationId,
        DateOnly preferredStartDate,
        DateOnly preferredEndDate)
    {
        var client = _store.Clients.FirstOrDefault(c => string.Equals(c.Id, clientId?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (client is null)
            return new OperationResult(false, $"Nem található kliens: '{clientId}'.");

        if (string.IsNullOrWhiteSpace(entryId))
            return new OperationResult(false, "A várólista-bejegyzés azonosítója nem lehet üres.");

        var normalizedId = entryId.Trim();
        if (_store.WaitingList.Any(w => string.Equals(w.Id, normalizedId, StringComparison.OrdinalIgnoreCase)))
            return new OperationResult(false, $"Már létezik várólista-bejegyzés '{normalizedId}' azonosítóval.");

        string? resolvedPsyId = null;
        if (!string.IsNullOrWhiteSpace(psychologistId))
        {
            var psy = _store.Psychologists.FirstOrDefault(p => string.Equals(p.Id, psychologistId.Trim(), StringComparison.OrdinalIgnoreCase));
            if (psy is null)
                return new OperationResult(false, $"Nem található pszichológus: '{psychologistId}'.");
            resolvedPsyId = psy.Id;
        }

        string? resolvedSpecId = null;
        if (!string.IsNullOrWhiteSpace(specializationId))
        {
            var spec = _store.Specialties.FirstOrDefault(s => string.Equals(s.Id, specializationId.Trim(), StringComparison.OrdinalIgnoreCase));
            if (spec is null)
                return new OperationResult(false, $"Nem található szakterület: '{specializationId}'.");
            resolvedSpecId = spec.Id;
        }

        if (resolvedPsyId is null && resolvedSpecId is null)
            return new OperationResult(false, "Várólistára legalább pszichológus vagy szakterület megadásával lehet jelentkezni.");

        if (preferredEndDate < preferredStartDate)
            return new OperationResult(false, "A dátumintervallum záró napja nem lehet korábbi a kezdő napnál.");

        if (resolvedPsyId is not null)
        {
            bool alreadyHasActiveForPsychologist = _store.WaitingList.Any(w =>
                w.Status == WaitingListStatus.Active &&
                string.Equals(w.ClientId, client.Id, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(w.PsychologistId, resolvedPsyId, StringComparison.OrdinalIgnoreCase));

            if (alreadyHasActiveForPsychologist)
                return new OperationResult(false, "Ehhez a pszichológushoz már van aktív várólista-bejegyzésed.");
        }

        var entry = new WaitingListEntry(
            normalizedId,
            client.Id,
            resolvedPsyId,
            resolvedSpecId,
            preferredStartDate,
            preferredEndDate,
            _clock.Now,
            WaitingListStatus.Active);

        _store.AddWaitingListEntry(entry);
        return new OperationResult(true, "Sikeresen felkerültél a várólistára.");
    }

    public OperationResult CancelWaitingListEntry(string clientId, string entryId)
    {
        var entry = _store.WaitingList.FirstOrDefault(w => string.Equals(w.Id, entryId?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (entry is null)
            return new OperationResult(false, $"Nem található várólista-bejegyzés: '{entryId}'.");

        if (!string.Equals(entry.ClientId, clientId?.Trim(), StringComparison.OrdinalIgnoreCase))
            return new OperationResult(false, "Csak a saját várólistás kérésedet törölheted.");

        _store.RemoveWaitingListEntry(entry.Id);
        return new OperationResult(true, "A várólistás bejegyzés törölve.");
    }

    public IReadOnlyList<Booking> GetClientBookings(string clientId) =>
        _store.Bookings
            .Where(b => string.Equals(b.ClientId, clientId?.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(b => b.BookedAt)
            .ToList();

    public IReadOnlyList<WaitingListEntry> GetClientWaitingList(string clientId) =>
        _store.WaitingList
            .Where(w => string.Equals(w.ClientId, clientId?.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(w => w.CreatedAt)
            .ToList();

    private OperationResult ValidateSlotBookable(TimeSlot slot, DateTime now)
    {
        if (!slot.IsActive)
            return new OperationResult(false, "Az idősáv inaktív.");

        if (slot.StartTime <= now)
            return new OperationResult(false, "Az idősáv már elkezdődött vagy lejárt.");

        if (IsSlotBooked(slot.Id))
            return new OperationResult(false, "Az idősáv már le van foglalva.");

        var psy = _store.Psychologists.FirstOrDefault(p => string.Equals(p.Id, slot.PsychologistId, StringComparison.OrdinalIgnoreCase));
        if (psy is null || !psy.IsActive)
            return new OperationResult(false, "Az idősávhoz tartozó pszichológus nem aktív.");

        var spec = _store.Specialties.FirstOrDefault(s => string.Equals(s.Id, slot.SpecializationId, StringComparison.OrdinalIgnoreCase));
        if (spec is null || !spec.IsActive)
            return new OperationResult(false, "Az idősávhoz tartozó szakterület nem aktív.");

        return new OperationResult(true, "Foglalható.");
    }

    private bool IsSlotBooked(string slotId) =>
        _store.Bookings.Any(b =>
            string.Equals(b.SlotId, slotId, StringComparison.OrdinalIgnoreCase) &&
            b.Status != BookingStatus.Cancelled);

    private static bool MatchesSlot(WaitingListEntry entry, TimeSlot slot)
    {
        var slotDate = DateOnly.FromDateTime(slot.StartTime);
        if (slotDate < entry.PreferredStartDate || slotDate > entry.PreferredEndDate)
            return false;

        if (!string.IsNullOrWhiteSpace(entry.PsychologistId) &&
            !string.Equals(entry.PsychologistId, slot.PsychologistId, StringComparison.OrdinalIgnoreCase))
            return false;

        if (!string.IsNullOrWhiteSpace(entry.SpecializationId) &&
            !string.Equals(entry.SpecializationId, slot.SpecializationId, StringComparison.OrdinalIgnoreCase))
            return false;

        return true;
    }
}

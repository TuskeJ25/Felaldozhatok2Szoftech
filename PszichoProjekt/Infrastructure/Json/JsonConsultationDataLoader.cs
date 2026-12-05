using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Text.Json;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Domain.Entities;
using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Infrastructure.Json;

public sealed class JsonConsultationDataLoader : IConsultationDataLoader
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = false
    };

    public LoadedConsultationData LoadFromFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new DataValidationException("A JSON adatfájl elérési útja nem lehet üres.");

        if (!File.Exists(filePath))
            throw new DataValidationException($"A megadott JSON adatfájl nem található: '{filePath}'.");

        string jsonContent;
        try
        {
            jsonContent = File.ReadAllText(filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataValidationException($"Nem sikerült beolvasni a JSON fájlt: '{filePath}'.", ex);
        }

        ConsultationDatasetDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<ConsultationDatasetDto>(jsonContent, SerializerOptions);
        }
        catch (JsonException ex)
        {
            throw new DataValidationException("Hibás JSON-formátum a bemeneti fájlban.", ex);
        }

        if (dto is null)
            throw new DataValidationException("A JSON gyökérobjektuma üres vagy érvénytelen.");

        var specialties = ParseAndValidateSpecialties(dto.Specializations ?? []);
        var specialtyMap = specialties.ToDictionary(s => s.Id, StringComparer.OrdinalIgnoreCase);

        var psychologists = ParseAndValidatePsychologists(dto.Psychologists ?? [], specialtyMap);
        var psychologistMap = psychologists.ToDictionary(p => p.Id, StringComparer.OrdinalIgnoreCase);

        var clients = ParseAndValidateClients(dto.Clients ?? []);
        var clientMap = clients.ToDictionary(c => c.Id, StringComparer.OrdinalIgnoreCase);

        var timeSlots = ParseAndValidateTimeSlots(dto.TimeSlots ?? [], psychologistMap, specialtyMap);
        var slotMap = timeSlots.ToDictionary(t => t.Id, StringComparer.OrdinalIgnoreCase);

        var bookings = ParseAndValidateBookings(dto.Bookings ?? [], slotMap, clientMap);
        var waitingList = ParseAndValidateWaitingList(dto.WaitingList ?? [], clientMap, psychologistMap, specialtyMap);

        return new LoadedConsultationData(
            specialties,
            psychologists,
            clients,
            timeSlots,
            bookings,
            waitingList);
    }

    private static List<Specialty> ParseAndValidateSpecialties(List<SpecialtyDto> dtos)
    {
        var result = new List<Specialty>(dtos.Count);
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in dtos)
        {
            var id = RequireNonEmpty(item.SpecId, "szakterület (specId)");
            EnsureUniqueId(seenIds, id, "szakterület");

            var name = RequireNonEmpty(item.Name, $"szakterület ('{id}') neve");
            var description = item.Description?.Trim() ?? string.Empty;

            if (item.Active is null)
                throw new DataValidationException($"A(z) '{id}' szakterület 'active' mezője kötelező.");

            result.Add(new Specialty(id, name, description, item.Active.Value));
        }

        return result;
    }

    private static List<Psychologist> ParseAndValidatePsychologists(
        List<PsychologistDto> dtos,
        IReadOnlyDictionary<string, Specialty> specialtyMap)
    {
        var result = new List<Psychologist>(dtos.Count);
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in dtos)
        {
            var id = RequireNonEmpty(item.PsychologistId, "pszichológus (psychologistId)");
            EnsureUniqueId(seenIds, id, "pszichológus");

            var name = RequireNonEmpty(item.Name, $"pszichológus ('{id}') neve");
            var email = RequireNonEmpty(item.Email, $"pszichológus ('{id}') email címe");
            var phone = string.IsNullOrWhiteSpace(item.Phone) ? null : item.Phone.Trim();

            if (item.Active is null)
                throw new DataValidationException($"A(z) '{id}' pszichológus 'active' mezője kötelező.");

            if (item.SpecializationIds is null || item.SpecializationIds.Count == 0)
                throw new DataValidationException($"A(z) '{id}' pszichológushoz legalább egy szakterületet meg kell adni.");

            var distinctSpecIds = new List<string>();
            var seenSpecIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var rawSpecId in item.SpecializationIds)
            {
                var specId = RequireNonEmpty(rawSpecId, $"pszichológus ('{id}') szakterület-azonosítója");
                if (!specialtyMap.TryGetValue(specId, out var spec))
                    throw new DataValidationException($"A(z) '{id}' pszichológus nem létező szakterületre hivatkozik: '{specId}'.");

                if (seenSpecIds.Add(specId))
                    distinctSpecIds.Add(spec.Id);
            }

            if (item.Active.Value)
            {
                bool hasAnyActiveSpecialty = distinctSpecIds.Any(sid => specialtyMap[sid].IsActive);
                if (!hasAnyActiveSpecialty)
                {
                    throw new DataValidationException(
                        $"Az aktív '{id}' pszichológushoz legalább egy aktív szakterületnek kell tartoznia.");
                }
            }

            result.Add(new Psychologist(id, name, email, phone, distinctSpecIds, item.Active.Value));
        }

        return result;
    }

    private static List<Client> ParseAndValidateClients(List<ClientDto> dtos)
    {
        var result = new List<Client>(dtos.Count);
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in dtos)
        {
            var id = RequireNonEmpty(item.ClientId, "kliens (clientId)");
            EnsureUniqueId(seenIds, id, "kliens");

            var name = RequireNonEmpty(item.Name, $"kliens ('{id}') neve");
            var email = RequireNonEmpty(item.Email, $"kliens ('{id}') email címe");
            var phone = string.IsNullOrWhiteSpace(item.Phone) ? null : item.Phone.Trim();

            result.Add(new Client(id, name, email, phone));
        }

        return result;
    }

    private static List<TimeSlot> ParseAndValidateTimeSlots(
        List<TimeSlotDto> dtos,
        IReadOnlyDictionary<string, Psychologist> psychologistMap,
        IReadOnlyDictionary<string, Specialty> specialtyMap)
    {
        var result = new List<TimeSlot>(dtos.Count);
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in dtos)
        {
            var id = RequireNonEmpty(item.SlotId, "idősáv (slotId)");
            EnsureUniqueId(seenIds, id, "idősáv");

            var psychologistId = RequireNonEmpty(item.PsychologistId, $"idősáv ('{id}') pszichológus-azonosítója");
            if (!psychologistMap.TryGetValue(psychologistId, out var psychologist))
                throw new DataValidationException($"A(z) '{id}' idősáv nem létező pszichológusra hivatkozik: '{psychologistId}'.");

            var specializationId = RequireNonEmpty(item.SpecializationId, $"idősáv ('{id}') szakterület-azonosítója");
            if (!specialtyMap.TryGetValue(specializationId, out var specialty))
                throw new DataValidationException($"A(z) '{id}' idősáv nem létező szakterületre hivatkozik: '{specializationId}'.");

            bool isAssignedToPsychologist = psychologist.SpecializationIds.Any(
                sid => string.Equals(sid, specialty.Id, StringComparison.OrdinalIgnoreCase));

            if (!isAssignedToPsychologist)
            {
                throw new DataValidationException(
                    $"A(z) '{id}' idősávhoz tartozó '{specialty.Id}' szakterület nincs hozzárendelve a(z) '{psychologist.Id}' pszichológushoz.");
            }

            var startTime = ParseDateTime(item.StartTime, $"idősáv ('{id}') kezdési időpontja (startTime)");

            if (item.DurationMinutes is null || item.DurationMinutes <= 0)
                throw new DataValidationException($"A(z) '{id}' idősáv időtartama (durationMinutes) pozitív egész kell legyen.");

            if (item.Price is null || item.Price < 0)
                throw new DataValidationException($"A(z) '{id}' idősáv ára (price) nem lehet negatív.");

            var type = ParseConsultationType(item.Type, id);

            result.Add(new TimeSlot(
                id,
                psychologist.Id,
                specialty.Id,
                startTime,
                item.DurationMinutes.Value,
                type,
                item.Price.Value,
                isActive: true));
        }

        // Aktív idősávok átfedésének ellenőrzése pszichológusonként
        var slotsByPsychologist = result.Where(s => s.IsActive).GroupBy(s => s.PsychologistId);
        foreach (var group in slotsByPsychologist)
        {
            var ordered = group.OrderBy(s => s.StartTime).ToList();
            for (int i = 1; i < ordered.Count; i++)
            {
                var prev = ordered[i - 1];
                var curr = ordered[i];
                if (curr.StartTime < prev.EndTime)
                {
                    throw new DataValidationException(
                        $"A(z) '{group.Key}' pszichológus aktív idősávjai átfedik egymást: '{prev.Id}' és '{curr.Id}'.");
                }
            }
        }

        return result;
    }

    private static List<Booking> ParseAndValidateBookings(
        List<BookingDto> dtos,
        IReadOnlyDictionary<string, TimeSlot> slotMap,
        IReadOnlyDictionary<string, Client> clientMap)
    {
        var result = new List<Booking>(dtos.Count);
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var activeBookedSlots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in dtos)
        {
            var id = RequireNonEmpty(item.BookingId, "foglalás (bookingId)");
            EnsureUniqueId(seenIds, id, "foglalás");

            var slotId = RequireNonEmpty(item.SlotId, $"foglalás ('{id}') idősáv-azonosítója (slotId)");
            if (!slotMap.TryGetValue(slotId, out var slot))
                throw new DataValidationException($"A(z) '{id}' foglalás nem létező idősávra hivatkozik: '{slotId}'.");

            var clientId = RequireNonEmpty(item.ClientId, $"foglalás ('{id}') kliens-azonosítója (clientId)");
            if (!clientMap.TryGetValue(clientId, out var client))
                throw new DataValidationException($"A(z) '{id}' foglalás nem létező kliensre hivatkozik: '{clientId}'.");

            var bookedAt = ParseDateTime(item.BookedAt, $"foglalás ('{id}') létrehozási időpontja (bookedAt)");

            if (item.BookedPrice is null || item.BookedPrice < 0)
                throw new DataValidationException($"A(z) '{id}' foglalás ára (bookedPrice) nem lehet negatív.");

            var status = ParseBookingStatus(item.Status, id);

            DateTime? cancelledAt = null;
            if (!string.IsNullOrWhiteSpace(item.CancelledAt))
                cancelledAt = ParseDateTime(item.CancelledAt, $"foglalás ('{id}') lemondási időpontja (cancelledAt)");

            if (status == BookingStatus.Cancelled && cancelledAt is null)
                throw new DataValidationException($"A lemondott ('cancelled') '{id}' foglaláshoz kötelező a 'cancelledAt' mező.");

            if (status != BookingStatus.Cancelled && (cancelledAt is not null || item.CancelledWithinFreeWindow is not null))
                throw new DataValidationException($"A nem lemondott ('{item.Status}') '{id}' foglalásnál nem lehet lemondási adat.");

            if (status != BookingStatus.Cancelled && !activeBookedSlots.Add(slot.Id))
                throw new DataValidationException($"A(z) '{slot.Id}' idősávhoz több aktív foglalás tartozik.");

            result.Add(new Booking(
                id,
                slot.Id,
                client.Id,
                bookedAt,
                item.BookedPrice.Value,
                status,
                cancelledAt,
                item.CancelledWithinFreeWindow));
        }

        return result;
    }

    private static List<WaitingListEntry> ParseAndValidateWaitingList(
        List<WaitingListEntryDto> dtos,
        IReadOnlyDictionary<string, Client> clientMap,
        IReadOnlyDictionary<string, Psychologist> psychologistMap,
        IReadOnlyDictionary<string, Specialty> specialtyMap)
    {
        var result = new List<WaitingListEntry>(dtos.Count);
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var activeClientPsychologistPairs = new HashSet<(string ClientId, string PsychologistId)>();

        foreach (var item in dtos)
        {
            var id = RequireNonEmpty(item.WaitId, "várólista-bejegyzés (waitId)");
            EnsureUniqueId(seenIds, id, "várólista-bejegyzés");

            var clientId = RequireNonEmpty(item.ClientId, $"várólista ('{id}') kliens-azonosítója (clientId)");
            if (!clientMap.TryGetValue(clientId, out var client))
                throw new DataValidationException($"A(z) '{id}' várólista-bejegyzés nem létező kliensre hivatkozik: '{clientId}'.");

            string? psychologistId = null;
            if (!string.IsNullOrWhiteSpace(item.PsychologistId))
            {
                var rawPsyId = item.PsychologistId.Trim();
                if (!psychologistMap.TryGetValue(rawPsyId, out var psychologist))
                    throw new DataValidationException($"A(z) '{id}' várólista-bejegyzés nem létező pszichológusra hivatkozik: '{rawPsyId}'.");
                psychologistId = psychologist.Id;
            }

            string? specializationId = null;
            if (!string.IsNullOrWhiteSpace(item.SpecializationId))
            {
                var rawSpecId = item.SpecializationId.Trim();
                if (!specialtyMap.TryGetValue(rawSpecId, out var specialty))
                    throw new DataValidationException($"A(z) '{id}' várólista-bejegyzés nem létező szakterületre hivatkozik: '{rawSpecId}'.");
                specializationId = specialty.Id;
            }

            if (psychologistId is null && specializationId is null)
                throw new DataValidationException($"A(z) '{id}' várólista-bejegyzésnél legalább pszichológust vagy szakterületet meg kell adni.");

            var startDate = ParseDateOnly(item.PreferredStartDate, $"várólista ('{id}') kezdő dátuma (preferredStartDate)");
            var endDate = ParseDateOnly(item.PreferredEndDate, $"várólista ('{id}') záró dátuma (preferredEndDate)");
            if (endDate < startDate)
                throw new DataValidationException($"A(z) '{id}' várólista-bejegyzés záró dátuma nem lehet korábbi a kezdő dátumnál.");

            var createdAt = ParseDateTime(item.CreatedAt, $"várólista ('{id}') létrehozási időpontja (createdAt)");
            var status = ParseWaitingListStatus(item.Status, id);

            if (status == WaitingListStatus.Active && psychologistId is not null)
            {
                var key = (client.Id, psychologistId);
                if (!activeClientPsychologistPairs.Add(key))
                {
                    throw new DataValidationException(
                        $"A(z) '{client.Id}' kliensnek már van aktív várólista-bejegyzése a(z) '{psychologistId}' pszichológushoz.");
                }
            }

            result.Add(new WaitingListEntry(
                id,
                client.Id,
                psychologistId,
                specializationId,
                startDate,
                endDate,
                createdAt,
                status));
        }

        return result;
    }

    private static string RequireNonEmpty(string? value, string fieldLabel)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DataValidationException($"Hiányzó vagy üres kötelező mező: {fieldLabel}.");
        return value.Trim();
    }

    private static void EnsureUniqueId(HashSet<string> seenIds, string id, string entityLabel)
    {
        if (!seenIds.Add(id))
            throw new DataValidationException($"Duplikált {entityLabel}-azonosító a fájlban: '{id}'.");
    }

    private static DateTime ParseDateTime(string? raw, string fieldLabel)
    {
        var text = RequireNonEmpty(raw, fieldLabel);
        if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dt))
            return dt;
        throw new DataValidationException($"Érvénytelen dátum/idő formátum ({fieldLabel}): '{text}'.");
    }

    private static DateOnly ParseDateOnly(string? raw, string fieldLabel)
    {
        var text = RequireNonEmpty(raw, fieldLabel);
        if (DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date;
        throw new DataValidationException($"Érvénytelen dátum formátum ({fieldLabel}, elvárt: ÉÉÉÉ-HH-NN): '{text}'.");
    }

    private static ConsultationType ParseConsultationType(string? raw, string slotId)
    {
        var normalized = RequireNonEmpty(raw, $"idősáv ('{slotId}') típusa (type)").ToLowerInvariant();
        return normalized switch
        {
            "personal" or "személyes" => ConsultationType.Personal,
            "online" => ConsultationType.Online,
            _ => throw new DataValidationException($"Ismeretlen konzultációtípus a(z) '{slotId}' idősávban: '{raw}'.")
        };
    }

    private static BookingStatus ParseBookingStatus(string? raw, string bookingId)
    {
        var normalized = RequireNonEmpty(raw, $"foglalás ('{bookingId}') státusza (status)").ToLowerInvariant();
        return normalized switch
        {
            "booked" => BookingStatus.Booked,
            "confirmed" => BookingStatus.Confirmed,
            "cancelled" => BookingStatus.Cancelled,
            "completed" => BookingStatus.Completed,
            "no_show" => BookingStatus.NoShow,
            _ => throw new DataValidationException($"Ismeretlen foglalásstátusz a(z) '{bookingId}' foglalásban: '{raw}'.")
        };
    }

    private static WaitingListStatus ParseWaitingListStatus(string? raw, string waitId)
    {
        var normalized = RequireNonEmpty(raw, $"várólista ('{waitId}') státusza (status)").ToLowerInvariant();
        return normalized switch
        {
            "active" => WaitingListStatus.Active,
            "fulfilled" => WaitingListStatus.Fulfilled,
            "cancelled" => WaitingListStatus.Cancelled,
            _ => throw new DataValidationException($"Ismeretlen várólista-státusz a(z) '{waitId}' bejegyzésben: '{raw}'.")
        };
    }
}

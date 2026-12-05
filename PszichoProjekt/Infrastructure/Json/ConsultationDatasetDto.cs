using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace PszichoProjekt.Infrastructure.Json;

internal sealed class ConsultationDatasetDto
{
    [JsonPropertyName("specializations")]
    public List<SpecialtyDto>? Specializations { get; set; }

    [JsonPropertyName("psychologists")]
    public List<PsychologistDto>? Psychologists { get; set; }

    [JsonPropertyName("clients")]
    public List<ClientDto>? Clients { get; set; }

    [JsonPropertyName("timeSlots")]
    public List<TimeSlotDto>? TimeSlots { get; set; }

    [JsonPropertyName("bookings")]
    public List<BookingDto>? Bookings { get; set; }

    [JsonPropertyName("waitingList")]
    public List<WaitingListEntryDto>? WaitingList { get; set; }
}

internal sealed class SpecialtyDto
{
    [JsonPropertyName("specId")]
    public string? SpecId { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("active")]
    public bool? Active { get; set; }
}

internal sealed class PsychologistDto
{
    [JsonPropertyName("psychologistId")]
    public string? PsychologistId { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("specializationIds")]
    public List<string>? SpecializationIds { get; set; }

    [JsonPropertyName("active")]
    public bool? Active { get; set; }
}

internal sealed class ClientDto
{
    [JsonPropertyName("clientId")]
    public string? ClientId { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }
}

internal sealed class TimeSlotDto
{
    [JsonPropertyName("slotId")]
    public string? SlotId { get; set; }

    [JsonPropertyName("psychologistId")]
    public string? PsychologistId { get; set; }

    [JsonPropertyName("specializationId")]
    public string? SpecializationId { get; set; }

    [JsonPropertyName("startTime")]
    public string? StartTime { get; set; }

    [JsonPropertyName("durationMinutes")]
    public int? DurationMinutes { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("price")]
    public decimal? Price { get; set; }
}

internal sealed class BookingDto
{
    [JsonPropertyName("bookingId")]
    public string? BookingId { get; set; }

    [JsonPropertyName("slotId")]
    public string? SlotId { get; set; }

    [JsonPropertyName("clientId")]
    public string? ClientId { get; set; }

    [JsonPropertyName("bookedAt")]
    public string? BookedAt { get; set; }

    [JsonPropertyName("bookedPrice")]
    public decimal? BookedPrice { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("cancelledAt")]
    public string? CancelledAt { get; set; }

    [JsonPropertyName("cancelledWithinFreeWindow")]
    public bool? CancelledWithinFreeWindow { get; set; }
}

internal sealed class WaitingListEntryDto
{
    [JsonPropertyName("waitId")]
    public string? WaitId { get; set; }

    [JsonPropertyName("clientId")]
    public string? ClientId { get; set; }

    [JsonPropertyName("psychologistId")]
    public string? PsychologistId { get; set; }

    [JsonPropertyName("specializationId")]
    public string? SpecializationId { get; set; }

    [JsonPropertyName("preferredStartDate")]
    public string? PreferredStartDate { get; set; }

    [JsonPropertyName("preferredEndDate")]
    public string? PreferredEndDate { get; set; }

    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }
}

using System;
using System.Collections.Generic;
using System.Text;

using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Domain.Entities;

public sealed class Booking
{
    public Booking(
        string id,
        string slotId,
        string clientId,
        DateTime bookedAt,
        decimal bookedPrice,
        BookingStatus status,
        DateTime? cancelledAt = null,
        bool? cancelledWithinFreeWindow = null)
    {
        Id = id;
        SlotId = slotId;
        ClientId = clientId;
        BookedAt = bookedAt;
        BookedPrice = bookedPrice;
        Status = status;
        CancelledAt = cancelledAt;
        CancelledWithinFreeWindow = cancelledWithinFreeWindow;
    }

    public string Id { get; }
    public string SlotId { get; }
    public string ClientId { get; }
    public DateTime BookedAt { get; }
    public decimal BookedPrice { get; }
    public BookingStatus Status { get; set; }
    public DateTime? CancelledAt { get; set; }
    public bool? CancelledWithinFreeWindow { get; set; }
}

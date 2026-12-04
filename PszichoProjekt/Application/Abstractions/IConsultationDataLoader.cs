using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Domain.Entities;

namespace PszichoProjekt.Application.Abstractions
{
    public sealed record LoadedConsultationData(
        IReadOnlyList<Specialty> Specialities,
        IReadOnlyList<Psychologist> Psychologists,
        IReadOnlyList<Client> Clients,
        IReadOnlyList<TimeSlot> TimeSlots,
        IReadOnlyList<Booking> Bookings,
        IReadOnlyList<WaitingListEntry> WaitingList
    );
    public interface IConsultationDataLoader
    {
        LoadedConsultationData LoadFromFile(string filePath);
    }


}

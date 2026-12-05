using System;
using System.Collections.Generic;
using System.Text;

using System.Collections.ObjectModel;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Domain.Entities;
using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Presentation.ViewModels;

public sealed class PsychologistViewModel : ViewModelBase
{
    private readonly IPsychologistService _psychologistService;
    private readonly string _psychologistId;

    private Specialty? _selectedSpecialty;
    private DateTimeOffset _slotDate = DateTimeOffset.Now.AddDays(1);
    private TimeSpan _slotTime = new(10, 0, 0);
    private int _durationMinutes = 50;
    private ConsultationType _consultationType = ConsultationType.Personal;
    private decimal _price = 18000;

    private TimeSlot? _selectedTimeSlot;
    private Booking? _selectedBooking;
    private BookingStatus _closeStatus = BookingStatus.Completed;
    private string _feedbackMessage = string.Empty;

    public double GetPriceAsDouble(decimal value) => (double)value;
    public PsychologistViewModel(IPsychologistService psychologistService, string psychologistId)
    {
        _psychologistService = psychologistService ?? throw new ArgumentNullException(nameof(psychologistService));
        _psychologistId = psychologistId ?? throw new ArgumentNullException(nameof(psychologistId));

        ConsultationTypes = Enum.GetValues<ConsultationType>();
        CloseStatuses = [BookingStatus.Completed, BookingStatus.NoShow];

        RefreshAll();
    }

    public IReadOnlyList<ConsultationType> ConsultationTypes { get; }
    public IReadOnlyList<BookingStatus> CloseStatuses { get; }

    public ObservableCollection<Specialty> AssignedSpecialties { get; } = [];
    public ObservableCollection<TimeSlot> TimeSlots { get; } = [];
    public ObservableCollection<Booking> ActiveBookings { get; } = [];

    public Specialty? SelectedSpecialty
    {
        get => _selectedSpecialty;
        set => SetProperty(ref _selectedSpecialty, value);
    }

    public DateTimeOffset SlotDate
    {
        get => _slotDate;
        set => SetProperty(ref _slotDate, value);
    }

    public TimeSpan SlotTime
    {
        get => _slotTime;
        set => SetProperty(ref _slotTime, value);
    }

    public int DurationMinutes
    {
        get => _durationMinutes;
        set => SetProperty(ref _durationMinutes, value);
    }

    public ConsultationType ConsultationType
    {
        get => _consultationType;
        set => SetProperty(ref _consultationType, value);
    }

    public decimal Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    public TimeSlot? SelectedTimeSlot
    {
        get => _selectedTimeSlot;
        set => SetProperty(ref _selectedTimeSlot, value);
    }

    public Booking? SelectedBooking
    {
        get => _selectedBooking;
        set => SetProperty(ref _selectedBooking, value);
    }

    public BookingStatus CloseStatus
    {
        get => _closeStatus;
        set => SetProperty(ref _closeStatus, value);
    }

    public string FeedbackMessage
    {
        get => _feedbackMessage;
        set => SetProperty(ref _feedbackMessage, value);
    }

    public void CreateTimeSlot()
    {
        if (SelectedSpecialty is null)
        {
            FeedbackMessage = "Válassz ki egy szakterületet az idősávhoz.";
            return;
        }

        var startDateTime = SlotDate.DateTime.Date + SlotTime;
        var slotId = $"SLOT-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var result = _psychologistService.CreateTimeSlot(
            slotId,
            _psychologistId,
            SelectedSpecialty.Id,
            startDateTime,
            DurationMinutes,
            ConsultationType,
            Price);

        FeedbackMessage = result.Message;
        if (result.Success)
            RefreshAll();
    }

    public void DeactivateSelectedTimeSlot()
    {
        if (SelectedTimeSlot is null)
        {
            FeedbackMessage = "Válassz ki egy idősávot az inaktiváláshoz.";
            return;
        }

        var result = _psychologistService.DeactivateTimeSlot(_psychologistId, SelectedTimeSlot.Id);
        FeedbackMessage = result.Message;
        if (result.Success)
            RefreshAll();
    }

    public void CloseSelectedBooking()
    {
        if (SelectedBooking is null)
        {
            FeedbackMessage = "Válassz ki egy foglalást a lezáráshoz.";
            return;
        }

        var result = _psychologistService.CloseBookingAfterConsultation(_psychologistId, SelectedBooking.Id, CloseStatus);
        FeedbackMessage = result.Message;
        if (result.Success)
            RefreshAll();
    }

    public void RefreshAll()
    {
        AssignedSpecialties.Clear();
        foreach (var sp in _psychologistService.GetActiveAssignedSpecialties(_psychologistId))
            AssignedSpecialties.Add(sp);
        SelectedSpecialty ??= AssignedSpecialties.FirstOrDefault();

        TimeSlots.Clear();
        foreach (var ts in _psychologistService.GetPsychologistTimeSlots(_psychologistId))
            TimeSlots.Add(ts);

        ActiveBookings.Clear();
        foreach (var b in _psychologistService.GetActiveBookingsForPsychologist(_psychologistId))
            ActiveBookings.Add(b);
    }
}

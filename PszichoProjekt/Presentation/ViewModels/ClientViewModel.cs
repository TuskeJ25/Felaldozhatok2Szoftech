using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Application.Models;
using PszichoProjekt.Domain.Entities;

namespace PszichoProjekt.Presentation.ViewModels;

public sealed class ClientViewModel : ViewModelBase
{
    private readonly IClientService _clientService;
    private readonly IConsultationStore _store;
    private readonly string _clientId;

    private Specialty? _filterSpecialty;
    private Psychologist? _filterPsychologist;
    private DateTimeOffset? _filterDate;
    private AvailableSlotItem? _selectedAvailableSlot;
    private Booking? _selectedBooking;
    private WaitingListEntry? _selectedWaitingEntry;

    private Psychologist? _waitPsychologist;
    private Specialty? _waitSpecialty;
    private DateTimeOffset _waitStartDate = DateTimeOffset.Now;
    private DateTimeOffset _waitEndDate = DateTimeOffset.Now.AddDays(14);
    private string _feedbackMessage = string.Empty;

    public ClientViewModel(IClientService clientService, IConsultationStore store, string clientId)
    {
        _clientService = clientService ?? throw new ArgumentNullException(nameof(clientService));
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _clientId = clientId ?? throw new ArgumentNullException(nameof(clientId));

        Specialties = _store.Specialties;
        Psychologists = _store.Psychologists;

        RefreshAll();
    }

    public IReadOnlyList<Specialty> Specialties { get; }
    public IReadOnlyList<Psychologist> Psychologists { get; }

    public ObservableCollection<AvailableSlotItem> AvailableSlots { get; } = [];
    public ObservableCollection<Booking> MyBookings { get; } = [];
    public ObservableCollection<WaitingListEntry> MyWaitingList { get; } = [];

    public Specialty? FilterSpecialty
    {
        get => _filterSpecialty;
        set => SetProperty(ref _filterSpecialty, value);
    }

    public Psychologist? FilterPsychologist
    {
        get => _filterPsychologist;
        set => SetProperty(ref _filterPsychologist, value);
    }

    public DateTimeOffset? FilterDate
    {
        get => _filterDate;
        set => SetProperty(ref _filterDate, value);
    }

    public AvailableSlotItem? SelectedAvailableSlot
    {
        get => _selectedAvailableSlot;
        set => SetProperty(ref _selectedAvailableSlot, value);
    }

    public Booking? SelectedBooking
    {
        get => _selectedBooking;
        set => SetProperty(ref _selectedBooking, value);
    }

    public WaitingListEntry? SelectedWaitingEntry
    {
        get => _selectedWaitingEntry;
        set => SetProperty(ref _selectedWaitingEntry, value);
    }

    public Psychologist? WaitPsychologist
    {
        get => _waitPsychologist;
        set => SetProperty(ref _waitPsychologist, value);
    }

    public Specialty? WaitSpecialty
    {
        get => _waitSpecialty;
        set => SetProperty(ref _waitSpecialty, value);
    }

    public DateTimeOffset WaitStartDate
    {
        get => _waitStartDate;
        set => SetProperty(ref _waitStartDate, value);
    }

    public DateTimeOffset WaitEndDate
    {
        get => _waitEndDate;
        set => SetProperty(ref _waitEndDate, value);
    }

    public string FeedbackMessage
    {
        get => _feedbackMessage;
        set => SetProperty(ref _feedbackMessage, value);
    }

    public void SearchSlots()
    {
        DateOnly? dateFilter = FilterDate.HasValue ? DateOnly.FromDateTime(FilterDate.Value.DateTime) : null;
        var slots = _clientService.SearchAvailableSlots(FilterSpecialty?.Id, dateFilter, FilterPsychologist?.Id);

        AvailableSlots.Clear();
        foreach (var s in slots)
            AvailableSlots.Add(s);

        FeedbackMessage = $"{AvailableSlots.Count} szabad idősáv található.";
    }

    public void ClearFilters()
    {
        FilterSpecialty = null;
        FilterPsychologist = null;
        FilterDate = null;
        SearchSlots();
    }

    public void BookSelectedSlot()
    {
        if (SelectedAvailableSlot is null)
        {
            FeedbackMessage = "Válassz ki egy szabad idősávot a foglaláshoz.";
            return;
        }

        var bookingId = $"BOOK-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var result = _clientService.BookSlot(bookingId, _clientId, SelectedAvailableSlot.SlotId);
        FeedbackMessage = result.Message;

        if (result.Success)
            RefreshAll();
    }

    public void CancelSelectedBooking()
    {
        if (SelectedBooking is null)
        {
            FeedbackMessage = "Válassz ki egy foglalást a lemondáshoz.";
            return;
        }

        var result = _clientService.CancelBooking(_clientId, SelectedBooking.Id);
        FeedbackMessage = result.Message;

        if (result.Success)
            RefreshAll();
    }

    public void JoinWaitingList()
    {
        var entryId = $"WAIT-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var start = DateOnly.FromDateTime(WaitStartDate.DateTime);
        var end = DateOnly.FromDateTime(WaitEndDate.DateTime);

        var result = _clientService.JoinWaitingList(
            entryId,
            _clientId,
            WaitPsychologist?.Id,
            WaitSpecialty?.Id,
            start,
            end);

        FeedbackMessage = result.Message;

        if (result.Success)
            RefreshAll();
    }

    public void RemoveSelectedWaitingEntry()
    {
        if (SelectedWaitingEntry is null)
        {
            FeedbackMessage = "Válassz ki egy várólistás bejegyzést a törléshez.";
            return;
        }

        var result = _clientService.CancelWaitingListEntry(_clientId, SelectedWaitingEntry.Id);
        FeedbackMessage = result.Message;

        if (result.Success)
            RefreshAll();
    }

    public void RefreshAll()
    {
        SearchSlots();

        MyBookings.Clear();
        foreach (var b in _clientService.GetClientBookings(_clientId))
            MyBookings.Add(b);

        MyWaitingList.Clear();
        foreach (var w in _clientService.GetClientWaitingList(_clientId))
            MyWaitingList.Add(w);
    }
}

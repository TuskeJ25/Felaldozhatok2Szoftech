using System;
using System.Collections.Generic;
using System.Text;

using System.Collections.ObjectModel;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Application.Models;
using PszichoProjekt.Domain.Entities;

namespace PszichoProjekt.Presentation.ViewModels;

public sealed class AdminViewModel : ViewModelBase
{
    private readonly IAdminService _adminService;
    private readonly IStatisticsService _statisticsService;

    private string _newSpecId = string.Empty;
    private string _newSpecName = string.Empty;
    private string _newSpecDescription = string.Empty;
    private Specialty? _selectedSpecialty;

    private string _newPsyId = string.Empty;
    private string _newPsyName = string.Empty;
    private string _newPsyEmail = string.Empty;
    private string _newPsyPhone = string.Empty;
    private Specialty? _newPsySpecialty;
    private Psychologist? _selectedPsychologist;

    private DateTimeOffset _reportFromDate = DateTimeOffset.Now.AddDays(-30);
    private DateTimeOffset _reportToDate = DateTimeOffset.Now.AddDays(30);
    private string _feedbackMessage = string.Empty;

    public AdminViewModel(IAdminService adminService, IStatisticsService statisticsService)
    {
        _adminService = adminService ?? throw new ArgumentNullException(nameof(adminService));
        _statisticsService = statisticsService ?? throw new ArgumentNullException(nameof(statisticsService));

        RefreshLists();
        GenerateReport();
    }

    public ObservableCollection<Specialty> Specialties { get; } = [];
    public ObservableCollection<Psychologist> Psychologists { get; } = [];
    public ObservableCollection<string> UtilizationLines { get; } = [];
    public ObservableCollection<SpecialtyDemandItem> TopSpecialties { get; } = [];

    public string NewSpecId
    {
        get => _newSpecId;
        set => SetProperty(ref _newSpecId, value);
    }

    public string NewSpecName
    {
        get => _newSpecName;
        set => SetProperty(ref _newSpecName, value);
    }

    public string NewSpecDescription
    {
        get => _newSpecDescription;
        set => SetProperty(ref _newSpecDescription, value);
    }

    public Specialty? SelectedSpecialty
    {
        get => _selectedSpecialty;
        set
        {
            if (SetProperty(ref _selectedSpecialty, value) && value is not null)
            {
                NewSpecName = value.Name;
                NewSpecDescription = value.Description;
            }
        }
    }

    public string NewPsyId
    {
        get => _newPsyId;
        set => SetProperty(ref _newPsyId, value);
    }

    public string NewPsyName
    {
        get => _newPsyName;
        set => SetProperty(ref _newPsyName, value);
    }

    public string NewPsyEmail
    {
        get => _newPsyEmail;
        set => SetProperty(ref _newPsyEmail, value);
    }

    public string NewPsyPhone
    {
        get => _newPsyPhone;
        set => SetProperty(ref _newPsyPhone, value);
    }

    public Specialty? NewPsySpecialty
    {
        get => _newPsySpecialty;
        set => SetProperty(ref _newPsySpecialty, value);
    }

    public Psychologist? SelectedPsychologist
    {
        get => _selectedPsychologist;
        set
        {
            if (SetProperty(ref _selectedPsychologist, value) && value is not null)
            {
                NewPsyName = value.Name;
                NewPsyEmail = value.Email;
                NewPsyPhone = value.Phone ?? string.Empty;
            }
        }
    }

    public DateTimeOffset ReportFromDate
    {
        get => _reportFromDate;
        set => SetProperty(ref _reportFromDate, value);
    }

    public DateTimeOffset ReportToDate
    {
        get => _reportToDate;
        set => SetProperty(ref _reportToDate, value);
    }

    public string FeedbackMessage
    {
        get => _feedbackMessage;
        set => SetProperty(ref _feedbackMessage, value);
    }

    public void AddSpecialty()
    {
        var result = _adminService.AddSpecialty(NewSpecId, NewSpecName, NewSpecDescription, isActive: true);
        FeedbackMessage = result.Message;
        if (result.Success)
        {
            NewSpecId = string.Empty;
            NewSpecName = string.Empty;
            NewSpecDescription = string.Empty;
            RefreshLists();
        }
    }

    public void UpdateSelectedSpecialty()
    {
        if (SelectedSpecialty is null)
        {
            FeedbackMessage = "Válassz ki egy szakterületet a módosításhoz.";
            return;
        }

        var result = _adminService.UpdateSpecialty(SelectedSpecialty.Id, NewSpecName, NewSpecDescription);
        FeedbackMessage = result.Message;
        if (result.Success)
            RefreshLists();
    }

    public void DeactivateSelectedSpecialty()
    {
        if (SelectedSpecialty is null)
        {
            FeedbackMessage = "Válassz ki egy szakterületet az inaktiváláshoz.";
            return;
        }

        var result = _adminService.DeactivateSpecialty(SelectedSpecialty.Id);
        FeedbackMessage = result.Message;
        if (result.Success)
            RefreshLists();
    }

    public void AddPsychologist()
    {
        if (NewPsySpecialty is null)
        {
            FeedbackMessage = "Válassz ki legalább egy szakterületet a pszichológushoz.";
            return;
        }

        var result = _adminService.AddPsychologist(
            NewPsyId,
            NewPsyName,
            NewPsyEmail,
            string.IsNullOrWhiteSpace(NewPsyPhone) ? null : NewPsyPhone,
            [NewPsySpecialty.Id],
            isActive: true);

        FeedbackMessage = result.Message;
        if (result.Success)
        {
            NewPsyId = string.Empty;
            NewPsyName = string.Empty;
            NewPsyEmail = string.Empty;
            NewPsyPhone = string.Empty;
            RefreshLists();
        }
    }

    public void UpdateSelectedPsychologist()
    {
        if (SelectedPsychologist is null)
        {
            FeedbackMessage = "Válassz ki egy pszichológust a módosításhoz.";
            return;
        }

        var specIds = NewPsySpecialty is not null
            ? [NewPsySpecialty.Id]
            : SelectedPsychologist.SpecializationIds;

        var result = _adminService.UpdatePsychologist(
            SelectedPsychologist.Id,
            NewPsyName,
            NewPsyEmail,
            string.IsNullOrWhiteSpace(NewPsyPhone) ? null : NewPsyPhone,
            specIds);

        FeedbackMessage = result.Message;
        if (result.Success)
            RefreshLists();
    }

    public void DeactivateSelectedPsychologist()
    {
        if (SelectedPsychologist is null)
        {
            FeedbackMessage = "Válassz ki egy pszichológust az inaktiváláshoz.";
            return;
        }

        var result = _adminService.DeactivatePsychologist(SelectedPsychologist.Id);
        FeedbackMessage = result.Message;
        if (result.Success)
            RefreshLists();
    }

    public void GenerateReport()
    {
        var from = DateOnly.FromDateTime(ReportFromDate.DateTime);
        var to = DateOnly.FromDateTime(ReportToDate.DateTime);

        var report = _statisticsService.GeneratePeriodReport(from, to);

        UtilizationLines.Clear();
        foreach (var item in report.PsychologistsUtilization)
        {
            var line = item.IsInterpretable
                ? $"{item.PsychologistName}: {item.UtilizationPercentage:0.##}% ({item.BookedMinutes} / {item.TotalOfferedMinutes} perc)"
                : $"{item.PsychologistName}: nem értelmezhető (nincs meghirdetett idősáv az időszakban)";
            UtilizationLines.Add(line);
        }

        TopSpecialties.Clear();
        foreach (var spec in report.TopSpecialties)
            TopSpecialties.Add(spec);
    }

    public void RefreshLists()
    {
        Specialties.Clear();
        foreach (var s in _adminService.GetAllSpecialties())
            Specialties.Add(s);

        NewPsySpecialty ??= Specialties.FirstOrDefault(s => s.IsActive);

        Psychologists.Clear();
        foreach (var p in _adminService.GetAllPsychologists())
            Psychologists.Add(p);
    }
}

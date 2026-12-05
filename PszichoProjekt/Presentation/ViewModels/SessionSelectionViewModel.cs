using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Domain.Entities;
using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Presentation.ViewModels;

public sealed class SessionSelectionViewModel : ViewModelBase
{
    private readonly IConsultationStore _store;

    private UserRole _selectedRole = UserRole.Client;
    private Client? _selectedClient;
    private Psychologist? _selectedPsychologist;
    private string _statusMessage = string.Empty;

    public SessionSelectionViewModel(IConsultationStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        Clients = _store.Clients;
        Psychologists = _store.Psychologists;
        _selectedClient = Clients.FirstOrDefault();
        _selectedPsychologist = Psychologists.FirstOrDefault();
    }

    public IReadOnlyList<UserRole> Roles { get; } = Enum.GetValues<UserRole>();
    public IReadOnlyList<Client> Clients { get; }
    public IReadOnlyList<Psychologist> Psychologists { get; }

    public UserRole SelectedRole
    {
        get => _selectedRole;
        set
        {
            if (SetProperty(ref _selectedRole, value))
            {
                OnPropertyChanged(nameof(IsClientSelected));
                OnPropertyChanged(nameof(IsPsychologistSelected));
                StatusMessage = string.Empty;
            }
        }
    }

    public bool IsClientSelected => SelectedRole == UserRole.Client;
    public bool IsPsychologistSelected => SelectedRole == UserRole.Psychologist;

    public Client? SelectedClient
    {
        get => _selectedClient;
        set => SetProperty(ref _selectedClient, value);
    }

    public Psychologist? SelectedPsychologist
    {
        get => _selectedPsychologist;
        set => SetProperty(ref _selectedPsychologist, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public bool TryCreateSession(out ActiveSession? session)
    {
        session = null;
        StatusMessage = string.Empty;

        switch (SelectedRole)
        {
            case UserRole.Client:
                if (SelectedClient is null)
                {
                    StatusMessage = "Válassz ki egy klienst a belépéshez.";
                    return false;
                }
                session = new ActiveSession(UserRole.Client, SelectedClient.Id, SelectedClient.Name);
                return true;

            case UserRole.Psychologist:
                if (SelectedPsychologist is null)
                {
                    StatusMessage = "Válassz ki egy pszichológust a belépéshez.";
                    return false;
                }
                session = new ActiveSession(UserRole.Psychologist, SelectedPsychologist.Id, SelectedPsychologist.Name);
                return true;

            case UserRole.Administrator:
                session = new ActiveSession(UserRole.Administrator, "ADMIN", "Adminisztrátor");
                return true;

            default:
                StatusMessage = "Ismeretlen szerepkör.";
                return false;
        }
    }
}

public sealed record ActiveSession(UserRole Role, string UserId, string DisplayName);

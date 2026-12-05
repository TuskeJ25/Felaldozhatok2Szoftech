using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PszichoProjekt.Domain.Enums;
using PszichoProjekt.Presentation.ViewModels;

namespace PszichoProjekt.Presentation.Views;

public sealed partial class SessionSelectionPage : Page
{
    public SessionSelectionPage()
    {
        InitializeComponent();
        ViewModel = new SessionSelectionViewModel(PszichoProjekt.App.Current.Store);
    }

    public SessionSelectionViewModel ViewModel { get; }

    private void EnterButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ViewModel.TryCreateSession(out var session) || session is null)
        {
            return;
        }

        App.Current.CurrentSession = session;

        Type targetPage = session.Role switch
        {
            UserRole.Client => typeof(ClientPage),
            UserRole.Psychologist => typeof(PsychologistPage),
            UserRole.Administrator => typeof(AdminPage),
            _ => typeof(SessionSelectionPage)
        };

        Frame?.Navigate(targetPage);
    }
}
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PszichoProjekt.Presentation.ViewModels;

namespace PszichoProjekt.Presentation.Views;

public sealed partial class ClientPage : Page
{
    public ClientPage()
    {
        InitializeComponent();
        var clientId = App.Current.CurrentSession?.UserId ?? string.Empty;
        ViewModel = new ClientViewModel(App.Current.ClientService, App.Current.Store, clientId);
    }

    public ClientViewModel ViewModel { get; }

    private void SearchButton_Click(object sender, RoutedEventArgs e) => ViewModel.SearchSlots();
    private void ClearFiltersButton_Click(object sender, RoutedEventArgs e) => ViewModel.ClearFilters();
    private void BookSlotButton_Click(object sender, RoutedEventArgs e) => ViewModel.BookSelectedSlot();
    private void CancelBookingButton_Click(object sender, RoutedEventArgs e) => ViewModel.CancelSelectedBooking();
    private void JoinWaitingListButton_Click(object sender, RoutedEventArgs e) => ViewModel.JoinWaitingList();
    private void RemoveWaitingEntryButton_Click(object sender, RoutedEventArgs e) => ViewModel.RemoveSelectedWaitingEntry();

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        App.Current.CurrentSession = null;
        Frame?.Navigate(typeof(SessionSelectionPage));
    }
}

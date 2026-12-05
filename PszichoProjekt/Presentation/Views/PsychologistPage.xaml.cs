using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PszichoProjekt.Presentation.ViewModels;

namespace PszichoProjekt.Presentation.Views;

public sealed partial class PsychologistPage : Page
{
    public PsychologistPage()
    {
        InitializeComponent();
        var psyId = App.Current.CurrentSession?.UserId ?? string.Empty;
        ViewModel = new PsychologistViewModel(App.Current.PsychologistService, psyId);
    }

    public PsychologistViewModel ViewModel { get; }

    private void CreateSlotButton_Click(object sender, RoutedEventArgs e) => ViewModel.CreateTimeSlot();
    private void DeactivateSlotButton_Click(object sender, RoutedEventArgs e) => ViewModel.DeactivateSelectedTimeSlot();
    private void CloseBookingButton_Click(object sender, RoutedEventArgs e) => ViewModel.CloseSelectedBooking();

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        App.Current.CurrentSession = null;
        Frame?.Navigate(typeof(SessionSelectionPage));
    }
    private void PriceNumberBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
    {
        if (!double.IsNaN(args.NewValue))
        {
            ViewModel.Price = Convert.ToDecimal(args.NewValue);
        }
    }
}

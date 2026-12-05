using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PszichoProjekt.Presentation.ViewModels;

namespace PszichoProjekt.Presentation.Views;

public sealed partial class AdminPage : Page
{
    public AdminPage()
    {
        InitializeComponent();
        ViewModel = new AdminViewModel(App.Current.AdminService, App.Current.StatisticsService);
    }

    public AdminViewModel ViewModel { get; }

    private void AddSpecialtyButton_Click(object sender, RoutedEventArgs e) => ViewModel.AddSpecialty();
    private void UpdateSpecialtyButton_Click(object sender, RoutedEventArgs e) => ViewModel.UpdateSelectedSpecialty();
    private void DeactivateSpecialtyButton_Click(object sender, RoutedEventArgs e) => ViewModel.DeactivateSelectedSpecialty();

    private void AddPsychologistButton_Click(object sender, RoutedEventArgs e) => ViewModel.AddPsychologist();
    private void UpdatePsychologistButton_Click(object sender, RoutedEventArgs e) => ViewModel.UpdateSelectedPsychologist();
    private void DeactivatePsychologistButton_Click(object sender, RoutedEventArgs e) => ViewModel.DeactivateSelectedPsychologist();

    private void GenerateReportButton_Click(object sender, RoutedEventArgs e) => ViewModel.GenerateReport();

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        App.Current.CurrentSession = null;
        Frame?.Navigate(typeof(SessionSelectionPage));
    }
}

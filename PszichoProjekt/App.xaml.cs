using System;
using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Application.Services;
using PszichoProjekt.Infrastructure.Json;
using PszichoProjekt.Infrastructure.Persistence;
using PszichoProjekt.Infrastructure.Time;
using PszichoProjekt.Presentation.ViewModels;
using PszichoProjekt.Presentation.Views;

namespace PszichoProjekt;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : Microsoft.UI.Xaml.Application
{
    private Window? _window;

    /// <summary>
    /// Initializes the singleton application object. This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        InitializeComponent();
        Current = this;

        IClock clock = new SystemClock();
        IConsultationDataLoader dataLoader = new JsonConsultationDataLoader();
        var store = new InMemoryConsultationStore();

        Store = store;
        Clock = clock;
        AdminService = new AdminService(Store);
        PsychologistService = new PsychologistService(Store, Clock);
        ClientService = new ClientService(Store, Clock);
        StatisticsService = new StatisticsService(Store);

        try
        {
            var dataPath = Path.Combine(AppContext.BaseDirectory, "Assets", "consultation-data.json");
            var loadedData = dataLoader.LoadFromFile(dataPath);
            store.Initialize(loadedData);
        }
        catch (DataValidationException ex)
        {
            StartupErrorMessage = $"Adatbetöltési hiba induláskor: {ex.Message}";
        }
    }

    public static new App Current { get; private set; } = null!;

    public IConsultationStore Store { get; }
    public IClock Clock { get; }
    public IAdminService AdminService { get; }
    public IPsychologistService PsychologistService { get; }
    public IClientService ClientService { get; }
    public IStatisticsService StatisticsService { get; }

    public ActiveSession? CurrentSession { get; set; }
    public string? StartupErrorMessage { get; }

    /// <summary>
    /// Invoked when the application is launched.
    /// </summary>
    /// <param name="args">Details about the launch request and process.</param>
    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();

        if (_window.Content is not Frame rootFrame)
        {
            rootFrame = new Frame();
            _window.Content = rootFrame;
        }

        if (!string.IsNullOrWhiteSpace(StartupErrorMessage))
        {
            rootFrame.Content = new Page
            {
                Content = new TextBlock
                {
                    Text = StartupErrorMessage,
                    Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.IndianRed),
                    FontSize = 18,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(32)
                }
            };
        }
        else if (rootFrame.Content is null)
        {
            rootFrame.Navigate(typeof(SessionSelectionPage));
        }

        _window.Activate();
    }
}
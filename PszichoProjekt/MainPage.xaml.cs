using Microsoft.UI.Xaml.Controls;
using PszichoProjekt.Presentation.Views;

namespace PszichoProjekt.Presentation.Views;

/// <summary>
/// Fő konténeroldal, amely a szerepkör- és felhasználóválasztó nézetet indítja.
/// </summary>
public sealed partial class MainPage : Page
{
    public MainPage()
    {
        InitializeComponent();
        NavigateToSessionSelection();
    }

    private void NavigateToSessionSelection()
    {
        if (Content is Frame frame)
        {
            frame.Navigate(typeof(SessionSelectionPage));
        }
    }
}

using Proiektua.IkuspegiModeloak;
using Proiektua.Views;

namespace Proiektua.Views.Pages;

public partial class SaioaOrria : ContentPage
{
    public SaioaOrria()
    {
        InitializeComponent();

        SaioaIkuspegiModeloa ikuspegiModeloa = new();
        ikuspegiModeloa.SaioaHasiDa += SaioaHasiDa;
        BindingContext = ikuspegiModeloa;
    }

    private void SaioaHasiDa()
    {
        // After login, navigate to the app shell.
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Window? window = Application.Current?.Windows?.FirstOrDefault();
            if (window is not null)
            {
                window.Page = new AppShell();
                return;
            }

            // Fallback: no window available (should be rare).
            if (Application.Current is not null)
            {
                Application.Current.MainPage = new AppShell();
            }
        });
    }
}


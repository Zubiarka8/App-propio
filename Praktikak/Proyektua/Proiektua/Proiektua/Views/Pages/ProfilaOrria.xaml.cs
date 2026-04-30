using Proiektua.IkuspegiModeloak;

namespace Proiektua.Views.Pages;

public partial class ProfilaOrria : ContentPage
{
    public ProfilaOrria()
    {
        InitializeComponent();
        ProfilaIkuspegiModeloa ikuspegiModeloa = new();
        ikuspegiModeloa.SaioaItxiDa += SaioaItxiDa;
        BindingContext = ikuspegiModeloa;
    }

    private void SaioaItxiDa()
    {
        // Saioa itxi ondoren, login pantailara bueltatzen gara.
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Window? window = Application.Current?.Windows?.FirstOrDefault();
            if (window is not null)
            {
                window.Page = new SaioaOrria();
                return;
            }

            // Fallback: no window available (should be rare).
            if (Application.Current is not null)
            {
                Application.Current.MainPage = new SaioaOrria();
            }
        });
    }
}


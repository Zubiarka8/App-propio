using Proiektua.IkuspegiModeloak;

namespace Proiektua.Orriak;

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
        Application.Current!.Windows[0].Page = new SaioaOrria();
    }
}


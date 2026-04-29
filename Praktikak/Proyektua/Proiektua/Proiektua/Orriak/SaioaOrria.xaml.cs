using Proiektua.IkuspegiModeloak;

namespace Proiektua.Orriak;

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
        // Saioa hasi ondoren, AppShell-era salto egiten dugu.
        Application.Current!.Windows[0].Page = new AppShell();
    }
}


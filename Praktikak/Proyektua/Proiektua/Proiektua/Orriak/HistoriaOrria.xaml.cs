using Proiektua.IkuspegiModeloak;

namespace Proiektua.Orriak;

public partial class HistoriaOrria : ContentPage
{
    public HistoriaOrria()
    {
        InitializeComponent();
        BindingContext = new HistoriaIkuspegiModeloa();
    }
}


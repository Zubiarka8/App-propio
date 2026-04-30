using Proiektua.IkuspegiModeloak;

namespace Proiektua.Views.Pages;

public partial class HistoriaOrria : ContentPage
{
    public HistoriaOrria()
    {
        InitializeComponent();
        BindingContext = new HistoriaIkuspegiModeloa();
    }
}


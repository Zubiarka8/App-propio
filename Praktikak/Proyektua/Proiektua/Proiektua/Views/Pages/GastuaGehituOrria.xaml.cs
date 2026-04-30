using Proiektua.IkuspegiModeloak;

namespace Proiektua.Views.Pages;

public partial class GastuaGehituOrria : ContentPage
{
    public GastuaGehituOrria()
    {
        InitializeComponent();
        BindingContext = new GastuaGehituIkuspegiModeloa();
    }
}


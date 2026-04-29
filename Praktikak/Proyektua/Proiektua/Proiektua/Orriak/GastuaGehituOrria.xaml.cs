using Proiektua.IkuspegiModeloak;

namespace Proiektua.Orriak;

public partial class GastuaGehituOrria : ContentPage
{
    public GastuaGehituOrria()
    {
        InitializeComponent();
        BindingContext = new GastuaGehituIkuspegiModeloa();
    }
}


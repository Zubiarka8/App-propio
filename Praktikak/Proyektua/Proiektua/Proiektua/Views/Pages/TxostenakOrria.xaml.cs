using Proiektua.IkuspegiModeloak;

namespace Proiektua.Views.Pages;

public partial class TxostenakOrria : ContentPage
{
    public TxostenakOrria()
    {
        InitializeComponent();
        BindingContext = new TxostenakIkuspegiModeloa();
    }
}


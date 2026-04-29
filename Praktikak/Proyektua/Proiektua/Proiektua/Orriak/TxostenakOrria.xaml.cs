using Proiektua.IkuspegiModeloak;

namespace Proiektua.Orriak;

public partial class TxostenakOrria : ContentPage
{
    public TxostenakOrria()
    {
        InitializeComponent();
        BindingContext = new TxostenakIkuspegiModeloa();
    }
}


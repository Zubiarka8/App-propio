using Proiektua.IkuspegiModeloak;

namespace Proiektua.Orriak;

public partial class DashboardOrria : ContentPage
{
    public DashboardOrria()
    {
        InitializeComponent();
        BindingContext = new DashboardIkuspegiModeloa();
    }
}


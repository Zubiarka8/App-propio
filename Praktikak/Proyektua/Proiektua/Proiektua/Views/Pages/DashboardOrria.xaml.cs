using Proiektua.IkuspegiModeloak;

namespace Proiektua.Views.Pages;

public partial class DashboardOrria : ContentPage
{
    public DashboardOrria()
    {
        InitializeComponent();
        BindingContext = new DashboardIkuspegiModeloa();
    }
}


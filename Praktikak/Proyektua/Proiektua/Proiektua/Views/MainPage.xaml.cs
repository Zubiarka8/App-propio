using Proiektua.EskemaIkuspegia;

namespace Proiektua.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new EskemaIkuspegiModeloa();
        }
    }
}

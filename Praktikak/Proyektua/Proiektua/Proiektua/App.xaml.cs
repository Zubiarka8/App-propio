using Proiektua.DatuBasea;
using Proiektua.Orriak;
using Proiektua.Zerbitzuak;

namespace Proiektua
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            DatuBaseaEraikitzailea.SortuBeharrezkoa();
            DatuBaseaEraikitzailea.ErakutsiTaulakEtaZutabeak();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            SaioaZerbitzua saioa = new();
            Page hasierakoOrria = saioa.BadagoSaioa() ? new AppShell() : new SaioaOrria();
            return new Window(hasierakoOrria);
        }
    }
}
using Proiektua.DatuBasea;
using Proiektua.Views;
using Proiektua.Views.Pages;
using Proiektua.Zerbitzuak;
using System.Text;

namespace Proiektua
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            KonfiguratuCrashLoga();
            DatuBaseaEraikitzailea.SortuBeharrezkoa();
            DatuBaseaEraikitzailea.ErakutsiTaulakEtaZutabeak();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            SaioaZerbitzua saioa = new();
            Page hasierakoOrria = saioa.BadagoSaioa() ? new AppShell() : new SaioaOrria();
            return new Window(hasierakoOrria);
        }

        private static void KonfiguratuCrashLoga()
        {
            try
            {
                AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                {
                    try
                    {
                        Exception? ex = e.ExceptionObject as Exception;
                        IdatziCrashLoga("AppDomain.UnhandledException", ex, isTerminating: e.IsTerminating);
                    }
                    catch
                    {
                        // Swallow: last-resort handler.
                    }
                };

                TaskScheduler.UnobservedTaskException += (_, e) =>
                {
                    try
                    {
                        IdatziCrashLoga("TaskScheduler.UnobservedTaskException", e.Exception, isTerminating: false);
                        e.SetObserved();
                    }
                    catch
                    {
                        // Swallow: last-resort handler.
                    }
                };
            }
            catch
            {
                // Ignore logger setup errors.
            }
        }

        private static void IdatziCrashLoga(string iturria, Exception? ex, bool isTerminating)
        {
            try
            {
                string bidea = Path.Combine(FileSystem.AppDataDirectory, "crash.log");
                StringBuilder sb = new();
                sb.AppendLine("=== Crash ===");
                sb.AppendLine($"Utc: {DateTime.UtcNow:O}");
                sb.AppendLine($"Source: {iturria}");
                sb.AppendLine($"IsTerminating: {isTerminating}");
                sb.AppendLine($"Thread: {Environment.CurrentManagedThreadId}");
                if (ex is not null)
                {
                    sb.AppendLine("Exception:");
                    sb.AppendLine(ex.ToString());
                }
                else
                {
                    sb.AppendLine("Exception: <null>");
                }
                sb.AppendLine();

                File.AppendAllText(bidea, sb.ToString());
            }
            catch
            {
                // Ignore write errors.
            }
        }
    }
}
using System.Windows.Input;
using Proiektua.Zerbitzuak;

namespace Proiektua.IkuspegiModeloak;

/// <summary>
/// Dashboard sinplea: gastuen laburpena.
/// Zergatik: hasierako pantailan egoera azkar ikusteko.
/// </summary>
public sealed class DashboardIkuspegiModeloa : OinarrizkoIkuspegiModeloa
{
    private readonly GastuakZerbitzua _zerbitzua = new();
    private readonly SaioaZerbitzua _saioaZerbitzua = new();
    private bool _kargatzenAriDa;
    private string? _erroreMezua;
    private int _gastuKopurua;
    private double _zenbatekoaGuztira;

    public bool KargatzenAriDa
    {
        get => _kargatzenAriDa;
        private set => EzarriEremua(ref _kargatzenAriDa, value);
    }

    public string? ErroreMezua
    {
        get => _erroreMezua;
        private set => EzarriEremua(ref _erroreMezua, value);
    }

    public int GastuKopurua
    {
        get => _gastuKopurua;
        private set => EzarriEremua(ref _gastuKopurua, value);
    }

    public double ZenbatekoaGuztira
    {
        get => _zenbatekoaGuztira;
        private set => EzarriEremua(ref _zenbatekoaGuztira, value);
    }

    public ICommand BerrituKomandoa { get; }

    public DashboardIkuspegiModeloa()
    {
        BerrituKomandoa = new Command(async () => await BerrituAsync());
        _ = BerrituAsync();
    }

    private async Task BerrituAsync()
    {
        if (KargatzenAriDa) return;

        try
        {
            KargatzenAriDa = true;
            ErroreMezua = null;

            string? erabiltzaileId = _saioaZerbitzua.EskatuErabiltzaileId();
            var gastuak = string.IsNullOrWhiteSpace(erabiltzaileId)
                ? new List<DatuBasea.Ereduak.GastuLerroa>()
                : await _zerbitzua.IrakurriGastuLerroakErabiltzailearentzatAsync(erabiltzaileId);

            int kopurua = gastuak.Count;
            double guztira = 0;
            foreach (var gastua in gastuak)
            {
                guztira += gastua.Zenbatekoa_Guztira;
            }

            GastuKopurua = kopurua;
            ZenbatekoaGuztira = guztira;
        }
        catch (Exception ex)
        {
            ErroreMezua = ex.Message;
        }
        finally
        {
            KargatzenAriDa = false;
        }
    }
}


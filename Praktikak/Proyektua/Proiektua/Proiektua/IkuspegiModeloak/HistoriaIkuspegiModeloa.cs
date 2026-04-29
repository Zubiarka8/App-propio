using System.Collections.ObjectModel;
using System.Windows.Input;
using Proiektua.DatuBasea.Ereduak;
using Proiektua.Zerbitzuak;

namespace Proiektua.IkuspegiModeloak;

/// <summary>
/// Gastu-lerroren historiala erakusteko ViewModel-a.
/// Zergatik: UI-k datuak irakurri eta berritu ahal izateko, DB logika isolatuta edukita.
/// </summary>
public sealed class HistoriaIkuspegiModeloa : OinarrizkoIkuspegiModeloa
{
    private readonly GastuakZerbitzua _zerbitzua = new();
    private readonly SaioaZerbitzua _saioaZerbitzua = new();
    private bool _kargatzenAriDa;
    private string? _erroreMezua;

    public ObservableCollection<GastuLerroa> Gastuak { get; } = new();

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

    public ICommand BerrituKomandoa { get; }

    public HistoriaIkuspegiModeloa()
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
            List<GastuLerroa> gastuak = string.IsNullOrWhiteSpace(erabiltzaileId)
                ? new List<GastuLerroa>()
                : await _zerbitzua.IrakurriGastuLerroakErabiltzailearentzatAsync(erabiltzaileId);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                Gastuak.Clear();
                foreach (GastuLerroa gastua in gastuak)
                {
                    Gastuak.Add(gastua);
                }
            });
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


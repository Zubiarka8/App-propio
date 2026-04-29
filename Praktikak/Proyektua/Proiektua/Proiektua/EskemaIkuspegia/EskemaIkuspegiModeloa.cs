using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Proiektua.EskemaIkuspegia;

/// <summary>
/// Taulak eta zutabeak pantailan erakusteko ViewModel sinplea.
/// </summary>
public sealed class EskemaIkuspegiModeloa : INotifyPropertyChanged
{
    private readonly EskemaZerbitzua _zerbitzua = new();
    private bool _kargatzenAriDa;
    private string _dbBidea = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<TaulaEskema> Taulak { get; } = new();

    public string DbBidea
    {
        get => _dbBidea;
        private set
        {
            if (_dbBidea == value) return;
            _dbBidea = value;
            AldaketaJakinarazi();
        }
    }

    public bool KargatzenAriDa
    {
        get => _kargatzenAriDa;
        private set
        {
            if (_kargatzenAriDa == value) return;
            _kargatzenAriDa = value;
            AldaketaJakinarazi();
        }
    }

    public ICommand BerrituKomandoa { get; }

    public EskemaIkuspegiModeloa()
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
            DbBidea = _zerbitzua.EskatuDbBidea();

            List<TaulaEskema> taulak = await Task.Run(() => _zerbitzua.IrakurriTaulakEtaZutabeak());

            MainThread.BeginInvokeOnMainThread(() =>
            {
                Taulak.Clear();
                foreach (TaulaEskema taula in taulak)
                {
                    Taulak.Add(taula);
                }
            });
        }
        finally
        {
            KargatzenAriDa = false;
        }
    }

    private void AldaketaJakinarazi([CallerMemberName] string? propietatea = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propietatea));
    }
}


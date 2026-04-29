using System.Windows.Input;
using System.Globalization;
using Proiektua.DatuBasea.Ereduak;
using Proiektua.Zerbitzuak;

namespace Proiektua.IkuspegiModeloak;

/// <summary>
/// Profil pantailarako placeholder sinplea.
/// Zergatik: AppShell-eko tab egitura osatzeko, gero erabiltzailearen datuak lotzeko.
/// </summary>
public sealed class ProfilaIkuspegiModeloa : OinarrizkoIkuspegiModeloa
{
    private readonly SaioaZerbitzua _saioaZerbitzua = new();
    private readonly ErabiltzaileakZerbitzua _erabiltzaileakZerbitzua = new();
    private readonly PasahitzakZerbitzua _pasahitzakZerbitzua = new();
    private readonly AuditoretzaZerbitzua _auditoretzaZerbitzua = new();

    private bool _kargatzenAriDa;
    private string? _erroreMezua;
    private string _izena = string.Empty;
    private string _abizena = string.Empty;
    private string _abizena2 = string.Empty;
    private string _helbideElektronikoa = string.Empty;
    private string _dni = string.Empty;
    private string _kargoa = string.Empty;
    private string _rola = string.Empty;
    private string _sorkuntzaData = string.Empty;

    private string? _pasahitzZaharra;
    private string? _pasahitzBerria;
    private string? _pasahitzBerriaBerretsi;

    private Erabiltzailea? _unekoErabiltzailea;

    public event Action? SaioaItxiDa;

    public ICommand SaioaItxiKomandoa { get; }
    public ICommand BerrituKomandoa { get; }
    public ICommand PasahitzaAldatuKomandoa { get; }
    public ICommand DatuakGordeKomandoa { get; }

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

    // DB: Erabiltzaileak.Izena
    public string Izena
    {
        get => _izena;
        set => EzarriEremua(ref _izena, value);
    }

    // DB: Erabiltzaileak.Abizena
    public string Abizena
    {
        get => _abizena;
        set => EzarriEremua(ref _abizena, value);
    }

    // DB: Erabiltzaileak.Abizena2
    public string Abizena2
    {
        get => _abizena2;
        set => EzarriEremua(ref _abizena2, value);
    }

    // DB: Erabiltzaileak.HelbideElektronikoa
    public string HelbideElektronikoa
    {
        get => _helbideElektronikoa;
        set => EzarriEremua(ref _helbideElektronikoa, value);
    }

    public string DNI
    {
        get => _dni;
        set => EzarriEremua(ref _dni, value);
    }

    public string Kargoa
    {
        get => _kargoa;
        set => EzarriEremua(ref _kargoa, value);
    }

    public string Rola
    {
        get => _rola;
        set => EzarriEremua(ref _rola, value);
    }

    public string SorkuntzaData
    {
        get => _sorkuntzaData;
        private set => EzarriEremua(ref _sorkuntzaData, value);
    }

    public string? PasahitzZaharra
    {
        get => _pasahitzZaharra;
        set => EzarriEremua(ref _pasahitzZaharra, value);
    }

    public string? PasahitzBerria
    {
        get => _pasahitzBerria;
        set => EzarriEremua(ref _pasahitzBerria, value);
    }

    public string? PasahitzBerriaBerretsi
    {
        get => _pasahitzBerriaBerretsi;
        set => EzarriEremua(ref _pasahitzBerriaBerretsi, value);
    }

    public ProfilaIkuspegiModeloa()
    {
        SaioaItxiKomandoa = new Command(SaioaItxi);
        BerrituKomandoa = new Command(async () => await KargatuAsync());
        PasahitzaAldatuKomandoa = new Command(async () => await PasahitzaAldatuAsync());
        DatuakGordeKomandoa = new Command(async () => await DatuakGordeAsync());

        _ = KargatuAsync();
    }

    private async Task KargatuAsync()
    {
        if (KargatzenAriDa) return;

        try
        {
            KargatzenAriDa = true;
            ErroreMezua = null;

            string? erabiltzaileId = _saioaZerbitzua.EskatuErabiltzaileId();
            if (string.IsNullOrWhiteSpace(erabiltzaileId))
            {
                Izena = string.Empty;
                Abizena = string.Empty;
                HelbideElektronikoa = string.Empty;
                DNI = string.Empty;
                Kargoa = string.Empty;
                Rola = string.Empty;
                SorkuntzaData = string.Empty;
                _unekoErabiltzailea = null;
                return;
            }

            var erabiltzailea = await _erabiltzaileakZerbitzua.IrakurriErabiltzaileaAsync(erabiltzaileId);
            if (erabiltzailea is null)
            {
                Izena = string.Empty;
                Abizena = string.Empty;
                HelbideElektronikoa = string.Empty;
                DNI = string.Empty;
                Kargoa = string.Empty;
                Rola = string.Empty;
                SorkuntzaData = string.Empty;
                _unekoErabiltzailea = null;
                return;
            }

            _unekoErabiltzailea = erabiltzailea;
            Izena = erabiltzailea.Izena ?? string.Empty;
            Abizena = erabiltzailea.Abizena ?? string.Empty;
            Abizena2 = erabiltzailea.Abizena2 ?? string.Empty;
            HelbideElektronikoa = erabiltzailea.HelbideElektronikoa ?? string.Empty;
            DNI = erabiltzailea.DNI ?? string.Empty;
            Kargoa = erabiltzailea.Kargoa ?? string.Empty;
            Rola = erabiltzailea.Rola ?? string.Empty;
            SorkuntzaData = erabiltzailea.SorkuntzaData ?? string.Empty;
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

    private void SaioaItxi()
    {
        // Gailuko saioa garbitu: Preferences-en gordeta dagoen ErabiltzaileId ezabatzen da.
        _saioaZerbitzua.ItxiSaioa();
        SaioaItxiDa?.Invoke();
    }

    private async Task DatuakGordeAsync()
    {
        if (KargatzenAriDa) return;

        try
        {
            KargatzenAriDa = true;
            ErroreMezua = null;

            if (_unekoErabiltzailea is null || string.IsNullOrWhiteSpace(_unekoErabiltzailea.ErabiltzaileId))
            {
                ErroreMezua = "Lehenik saioa hasita egon behar duzu.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Izena))
            {
                ErroreMezua = "Izena sartu behar duzu.";
                return;
            }

            if (string.IsNullOrWhiteSpace(HelbideElektronikoa))
            {
                ErroreMezua = "Emaila sartu behar duzu.";
                return;
            }

            if (await _erabiltzaileakZerbitzua.BadagoEmailaAsync(HelbideElektronikoa, _unekoErabiltzailea.ErabiltzaileId))
            {
                ErroreMezua = "Email hori jada erabilita dago.";
                return;
            }

            if (!string.IsNullOrWhiteSpace(DNI) &&
                await _erabiltzaileakZerbitzua.BadagoDniAsync(DNI, _unekoErabiltzailea.ErabiltzaileId))
            {
                ErroreMezua = "DNI hori jada erabilita dago.";
                return;
            }

            await _erabiltzaileakZerbitzua.EguneratuProfilaAsync(
                erabiltzaileId: _unekoErabiltzailea.ErabiltzaileId,
                izena: Izena,
                abizena: Abizena,
                abizena2: Abizena2,
                dni: DNI,
                helbideElektronikoa: HelbideElektronikoa,
                kargoa: Kargoa,
                rola: Rola);

            _unekoErabiltzailea.Izena = Izena.Trim();
            _unekoErabiltzailea.Abizena = string.IsNullOrWhiteSpace(Abizena) ? null : Abizena.Trim();
            _unekoErabiltzailea.Abizena2 = string.IsNullOrWhiteSpace(Abizena2) ? null : Abizena2.Trim();
            _unekoErabiltzailea.DNI = string.IsNullOrWhiteSpace(DNI) ? null : DNI.Trim();
            _unekoErabiltzailea.HelbideElektronikoa = HelbideElektronikoa.Trim();
            _unekoErabiltzailea.Kargoa = string.IsNullOrWhiteSpace(Kargoa) ? null : Kargoa.Trim();
            _unekoErabiltzailea.Rola = string.IsNullOrWhiteSpace(Rola) ? null : Rola.Trim();

            await _auditoretzaZerbitzua.GehituEkintzaAsync(
                entitateId: _unekoErabiltzailea.ErabiltzaileId,
                erabiltzaileId: _unekoErabiltzailea.ErabiltzaileId,
                ekintza: "ProfilaEguneratu",
                deskribapena: "Erabiltzaileak bere profila eguneratu du.");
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

    private async Task PasahitzaAldatuAsync()
    {
        if (KargatzenAriDa) return;

        try
        {
            KargatzenAriDa = true;
            ErroreMezua = null;

            if (_unekoErabiltzailea is null || string.IsNullOrWhiteSpace(_unekoErabiltzailea.ErabiltzaileId))
            {
                ErroreMezua = "Lehenik saioa hasita egon behar duzu.";
                return;
            }

            if (string.IsNullOrWhiteSpace(PasahitzZaharra))
            {
                ErroreMezua = "Pasahitz zaharra sartu behar duzu.";
                return;
            }

            if (string.IsNullOrWhiteSpace(PasahitzBerria) || string.IsNullOrWhiteSpace(PasahitzBerriaBerretsi))
            {
                ErroreMezua = "Pasahitz berria eta berrespena sartu behar dituzu.";
                return;
            }

            if (!string.Equals(PasahitzBerria, PasahitzBerriaBerretsi, StringComparison.Ordinal))
            {
                ErroreMezua = "Pasahitz berriak ez datoz bat.";
                return;
            }

            bool zaharraOnaDa = _pasahitzakZerbitzua.EgiaztatuPasahitza(
                PasahitzZaharra,
                _unekoErabiltzailea.PasahitzHash,
                _unekoErabiltzailea.PasahitzGatza,
                _unekoErabiltzailea.PasahitzIterazioak);

            if (!zaharraOnaDa)
            {
                ErroreMezua = "Pasahitz zaharra okerra da.";
                return;
            }

            if (!_pasahitzakZerbitzua.PasahitzaBaliozkoaDa(PasahitzBerria))
            {
                ErroreMezua = "Pasahitz berriak gutxienez 8 karaktere izan behar ditu, eta letra + zenbaki bat eduki.";
                return;
            }

            var (hashBase64, gatzaBase64, iterazioak) = _pasahitzakZerbitzua.SortuHash(PasahitzBerria);
            string gaur = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            await _erabiltzaileakZerbitzua.EguneratuPasahitzaAsync(
                _unekoErabiltzailea.ErabiltzaileId,
                hashBase64,
                gatzaBase64,
                iterazioak,
                gaur);

            _unekoErabiltzailea.PasahitzHash = hashBase64;
            _unekoErabiltzailea.PasahitzGatza = gatzaBase64;
            _unekoErabiltzailea.PasahitzIterazioak = iterazioak;
            _unekoErabiltzailea.PasahitzaAldatuAzkena = gaur;

            await _auditoretzaZerbitzua.GehituEkintzaAsync(
                entitateId: _unekoErabiltzailea.ErabiltzaileId,
                erabiltzaileId: _unekoErabiltzailea.ErabiltzaileId,
                ekintza: "PasahitzaAldatu",
                deskribapena: "Erabiltzaileak bere pasahitza aldatu du.");

            PasahitzZaharra = null;
            PasahitzBerria = null;
            PasahitzBerriaBerretsi = null;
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


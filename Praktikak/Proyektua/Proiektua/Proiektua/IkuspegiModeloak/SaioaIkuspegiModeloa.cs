using Microsoft.Data.Sqlite;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Input;
using Proiektua.DatuBasea.Ereduak;
using Proiektua.Zerbitzuak;

namespace Proiektua.IkuspegiModeloak;

/// <summary>
/// Login/erregistro pantailako ViewModel-a.
/// Zergatik: email + pasahitza bidez saioa hasi, edo kontu berria sortu.
/// </summary>
public sealed class SaioaIkuspegiModeloa : OinarrizkoIkuspegiModeloa
{
    private readonly ErabiltzaileakZerbitzua _erabiltzaileakZerbitzua = new();
    private readonly SaioaZerbitzua _saioaZerbitzua = new();
    private readonly PasahitzakZerbitzua _pasahitzakZerbitzua = new();

    private bool _kargatzenAriDa;
    private string? _erroreMezua;

    private string _izena = string.Empty;
    private string? _abizena;
    private string? _abizena2;
    private string? _dni;
    private string? _kargoa;
    private string? _rola;
    private string? _helbideElektronikoa;
    private string? _pasahitzaErregistroa;
    private string? _pasahitzaErregistroaBerretsi;

    private string? _helbideElektronikoaSaioa;
    private string? _pasahitzaSaioa;

    public event Action? SaioaHasiDa;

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
    public string? Abizena
    {
        get => _abizena;
        set => EzarriEremua(ref _abizena, value);
    }

    // DB: Erabiltzaileak.Abizena2
    public string? Abizena2
    {
        get => _abizena2;
        set => EzarriEremua(ref _abizena2, value);
    }

    // DB: Erabiltzaileak.DNI
    public string? DNI
    {
        get => _dni;
        set => EzarriEremua(ref _dni, value);
    }

    // DB: Erabiltzaileak.Kargoa
    public string? Kargoa
    {
        get => _kargoa;
        set => EzarriEremua(ref _kargoa, value);
    }

    // DB: Erabiltzaileak.Rola
    public string? Rola
    {
        get => _rola;
        set => EzarriEremua(ref _rola, value);
    }

    // DB: Erabiltzaileak.HelbideElektronikoa
    public string? HelbideElektronikoa
    {
        get => _helbideElektronikoa;
        set => EzarriEremua(ref _helbideElektronikoa, value);
    }

    public ICommand SaioaHasiKomandoa { get; }
    public ICommand KontuaSortuKomandoa { get; }

    public string? PasahitzaErregistroa
    {
        get => _pasahitzaErregistroa;
        set => EzarriEremua(ref _pasahitzaErregistroa, value);
    }

    public string? PasahitzaErregistroaBerretsi
    {
        get => _pasahitzaErregistroaBerretsi;
        set => EzarriEremua(ref _pasahitzaErregistroaBerretsi, value);
    }

    public string? HelbideElektronikoaSaioa
    {
        get => _helbideElektronikoaSaioa;
        set => EzarriEremua(ref _helbideElektronikoaSaioa, value);
    }

    public string? PasahitzaSaioa
    {
        get => _pasahitzaSaioa;
        set => EzarriEremua(ref _pasahitzaSaioa, value);
    }

    public SaioaIkuspegiModeloa()
    {
        SaioaHasiKomandoa = new Command(async () => await SaioaHasiAsync());
        KontuaSortuKomandoa = new Command(async () => await KontuaSortuAsync());
    }

    private async Task ErakutsiErroreaAsync(string mezua)
    {
        ErroreMezua = mezua;
        if (Application.Current?.MainPage != null)
        {
            await Application.Current.MainPage.DisplayAlert("Errorea", mezua, "Ados");
        }
    }

    private async Task SaioaHasiAsync()
    {
        if (KargatzenAriDa) return;

        try
        {
            KargatzenAriDa = true;
            ErroreMezua = null;

            if (string.IsNullOrWhiteSpace(HelbideElektronikoaSaioa))
            {
                await ErakutsiErroreaAsync("Emaila sartu behar duzu.");
                return;
            }

            if (string.IsNullOrWhiteSpace(PasahitzaSaioa))
            {
                await ErakutsiErroreaAsync("Pasahitza sartu behar duzu.");
                return;
            }

            var erabiltzailea = await _erabiltzaileakZerbitzua.IrakurriErabiltzaileaEmailazAsync(HelbideElektronikoaSaioa);
            if (erabiltzailea is null)
            {
                await ErakutsiErroreaAsync("Email hori ez dago erregistratuta.");
                return;
            }

            if (string.IsNullOrWhiteSpace(erabiltzailea.PasahitzHash) ||
                string.IsNullOrWhiteSpace(erabiltzailea.PasahitzGatza) ||
                erabiltzailea.PasahitzIterazioak is null)
            {
                await ErakutsiErroreaAsync("Kontu honek ez du pasahitza konfiguratuta. Sortu kontu berria.");
                return;
            }

            bool baliozkoaDa = _pasahitzakZerbitzua.EgiaztatuPasahitza(
                PasahitzaSaioa,
                erabiltzailea.PasahitzHash,
                erabiltzailea.PasahitzGatza,
                erabiltzailea.PasahitzIterazioak);

            if (!baliozkoaDa)
            {
                await ErakutsiErroreaAsync("Pasahitza okerra da.");
                return;
            }

            _saioaZerbitzua.EzarriErabiltzaileId(erabiltzailea.ErabiltzaileId);
            SaioaHasiDa?.Invoke();
        }
        catch (Exception ex)
        {
            await ErakutsiErroreaAsync(ex.Message);
        }
        finally
        {
            KargatzenAriDa = false;
        }
    }

    private async Task KontuaSortuAsync()
    {
        if (KargatzenAriDa) return;

        try
        {
            KargatzenAriDa = true;
            ErroreMezua = null;

            if (string.IsNullOrWhiteSpace(Izena))
            {
                await ErakutsiErroreaAsync("Izena sartu behar duzu.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Abizena))
            {
                await ErakutsiErroreaAsync("Abizena sartu behar duzu.");
                return;
            }

            if (string.IsNullOrWhiteSpace(DNI))
            {
                await ErakutsiErroreaAsync("DNI sartu behar duzu.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Kargoa))
            {
                await ErakutsiErroreaAsync("Kargoa sartu behar duzu.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Rola))
            {
                await ErakutsiErroreaAsync("Rola sartu behar duzu.");
                return;
            }

            if (string.IsNullOrWhiteSpace(HelbideElektronikoa))
            {
                await ErakutsiErroreaAsync("Emaila sartu behar duzu.");
                return;
            }

            if (!Regex.IsMatch(HelbideElektronikoa, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                await ErakutsiErroreaAsync("Emailaren formatua ez da zuzena.");
                return;
            }

            if (await _erabiltzaileakZerbitzua.BadagoEmailaAsync(HelbideElektronikoa))
            {
                await ErakutsiErroreaAsync("Email hori jada erabilita dago.");
                return;
            }

            if (!Regex.IsMatch(DNI, @"^\d{8}[A-Za-z]$"))
            {
                await ErakutsiErroreaAsync("DNIaren formatua ez da zuzena (8 zenbaki eta letra bat).");
                return;
            }

            if (await _erabiltzaileakZerbitzua.BadagoDniAsync(DNI))
            {
                await ErakutsiErroreaAsync("DNI hori jada erabilita dago.");
                return;
            }

            if (string.IsNullOrWhiteSpace(PasahitzaErregistroa) || string.IsNullOrWhiteSpace(PasahitzaErregistroaBerretsi))
            {
                await ErakutsiErroreaAsync("Pasahitza eta berrespena sartu behar dituzu.");
                return;
            }

            if (!string.Equals(PasahitzaErregistroa, PasahitzaErregistroaBerretsi, StringComparison.Ordinal))
            {
                await ErakutsiErroreaAsync("Pasahitzak ez datoz bat.");
                return;
            }

            if (!_pasahitzakZerbitzua.PasahitzaBaliozkoaDa(PasahitzaErregistroa))
            {
                await ErakutsiErroreaAsync("Pasahitzak gutxienez 8 karaktere izan behar ditu, eta letra + zenbaki bat eduki.");
                return;
            }

            var (hashBase64, gatzaBase64, iterazioak) = _pasahitzakZerbitzua.SortuHash(PasahitzaErregistroa);
            string gaur = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            // UI -> DB mapaketa: Erabiltzaileak taulako zutabeak.
            Erabiltzailea erabiltzailea = new();

            // ErabiltzaileId: Erabiltzaileak taulako PK (TEXT). GUID batekin sortzen dugu.
            erabiltzailea.ErabiltzaileId = Guid.NewGuid().ToString("N");

            // Izena: Erabiltzaileak.Izena (TEXT NOT NULL).
            erabiltzailea.Izena = Izena?.Trim() ?? string.Empty;

            // Abizena: Erabiltzaileak.Abizena (TEXT, NULL).
            erabiltzailea.Abizena = Abizena.Trim();

            // Abizena2: Erabiltzaileak.Abizena2 (TEXT, NULL).
            erabiltzailea.Abizena2 = string.IsNullOrWhiteSpace(Abizena2) ? null : Abizena2.Trim();

            // DNI: Erabiltzaileak.DNI (TEXT, NULL).
            erabiltzailea.DNI = DNI.Trim();

            // HelbideElektronikoa: Erabiltzaileak.HelbideElektronikoa (TEXT, NULL).
            erabiltzailea.HelbideElektronikoa = HelbideElektronikoa.Trim();

            // Rola/Kargoa: erregistroan ere eskatzen ditugu.
            erabiltzailea.Rola = Rola.Trim();
            erabiltzailea.Kargoa = Kargoa.Trim();

            // SorkuntzaData: Erabiltzaileak.SorkuntzaData (TEXT NOT NULL). ISO-8601 formatuan gordetzen dugu.
            erabiltzailea.SorkuntzaData = gaur;

            // Pasahitza: hash bidez gordetzen dugu.
            erabiltzailea.PasahitzHash = hashBase64;
            erabiltzailea.PasahitzGatza = gatzaBase64;
            erabiltzailea.PasahitzIterazioak = iterazioak;
            erabiltzailea.PasahitzaAldatuAzkena = gaur;

            await _erabiltzaileakZerbitzua.GehituErabiltzaileaAsync(erabiltzailea);

            _saioaZerbitzua.EzarriErabiltzaileId(erabiltzailea.ErabiltzaileId);
            SaioaHasiDa?.Invoke();
        }
        catch (SqliteException ex) when (ex.Message.Contains("IX_Erabiltzaileak_HelbideElektronikoa", StringComparison.OrdinalIgnoreCase))
        {
            await ErakutsiErroreaAsync("Email hori jada erabilita dago.");
        }
        catch (SqliteException ex) when (ex.Message.Contains("UNIQUE constraint failed: Erabiltzaileak.HelbideElektronikoa", StringComparison.OrdinalIgnoreCase))
        {
            await ErakutsiErroreaAsync("Email hori jada erabilita dago.");
        }
        catch (SqliteException ex) when (ex.Message.Contains("IX_Erabiltzaileak_DNI", StringComparison.OrdinalIgnoreCase))
        {
            await ErakutsiErroreaAsync("DNI hori jada erabilita dago.");
        }
        catch (SqliteException ex) when (ex.Message.Contains("UNIQUE constraint failed: Erabiltzaileak.DNI", StringComparison.OrdinalIgnoreCase))
        {
            await ErakutsiErroreaAsync("DNI hori jada erabilita dago.");
        }
        catch (Exception ex)
        {
            await ErakutsiErroreaAsync(ex.Message);
        }
        finally
        {
            KargatzenAriDa = false;
        }
    }
}


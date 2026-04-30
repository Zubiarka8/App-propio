using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using Proiektua.DatuBasea.Ereduak;
using Proiektua.Zerbitzuak;

namespace Proiektua.IkuspegiModeloak;

/// <summary>
/// KM eta ticket gastu bat erregistratzeko ViewModel-a.
/// Zergatik: UI-ko eremuak DB-ko zutabe euskaradunekin (GastuLerroak) lotzeko.
/// </summary>
public sealed class GastuaGehituIkuspegiModeloa : OinarrizkoIkuspegiModeloa
{
    private readonly GastuakZerbitzua _zerbitzua = new();
    private readonly SaioaZerbitzua _saioaZerbitzua = new();

    private bool _kargatzenAriDa;
    private string? _erroreMezua;
    private string? _arrakastaMezua;

    // DB: GastuLerroak.TxostenId (bidaia-txostenaren identifikatzailea)
    private string _txostenId = string.Empty;

    // DB: GastuLerroak.KategoriaId (GastuKontzeptuak.KategoriaId FK)
    private int _kategoriaId;

    // DB: GastuLerroak.GastuData (testuan gordetzen da: ISO-8601)
    private DateTime _gastuData = DateTime.Today;

    // DB: GastuLerroak.GarraioBidea (aukerakoa)
    private string? _garraioBidea;

    // DB: GastuLerroak.Zenbatekoa_Guztira (REAL)
    private string _zenbatekoaGuztiraTestua = "0";

    // DB: GastuLerroak.Kilometroak (INTEGER)
    private string _kilometroakTestua = "0";

    // DB: GastuLerroak.TicketArgazkiBidea (aukerakoa)
    private string? _ticketArgazkiBidea;

    // DB: GastuLerroak.Oharrak (aukerakoa)
    private string? _oharrak;

    public ObservableCollection<TxostenAukera> TxostenAukerak { get; } = new();
    public ObservableCollection<GastuKontzeptua> Kontzeptuak { get; } = new();

    private TxostenAukera? _selectedTxostenAukera;
    private GastuKontzeptua? _selectedKontzeptua;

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

    public string? ArrakastaMezua
    {
        get => _arrakastaMezua;
        private set => EzarriEremua(ref _arrakastaMezua, value);
    }

    public string TxostenId
    {
        get => _txostenId;
        set => EzarriEremua(ref _txostenId, value);
    }

    public TxostenAukera? SelectedTxostenAukera
    {
        get => _selectedTxostenAukera;
        set
        {
            if (!EzarriEremua(ref _selectedTxostenAukera, value)) return;
            TxostenId = value?.TxostenId ?? string.Empty;
        }
    }

    public int KategoriaId
    {
        get => _kategoriaId;
        set => EzarriEremua(ref _kategoriaId, value);
    }

    public GastuKontzeptua? SelectedKontzeptua
    {
        get => _selectedKontzeptua;
        set
        {
            if (!EzarriEremua(ref _selectedKontzeptua, value)) return;
            KategoriaId = value?.KategoriaId ?? 0;

            string ibilgailuaBeharDu = value?.IbilgailuaBeharDu?.Trim() ?? "Ez";
            if (!string.Equals(ibilgailuaBeharDu, "Bai", StringComparison.OrdinalIgnoreCase))
            {
                Kilometroak = "0";
            }
        }
    }

    public DateTime GastuData
    {
        get => _gastuData;
        set => EzarriEremua(ref _gastuData, value);
    }

    public string? GarraioBidea
    {
        get => _garraioBidea;
        set => EzarriEremua(ref _garraioBidea, value);
    }

    public string Zenbatekoa_Guztira
    {
        get => _zenbatekoaGuztiraTestua;
        set => EzarriEremua(ref _zenbatekoaGuztiraTestua, value);
    }

    public string Kilometroak
    {
        get => _kilometroakTestua;
        set => EzarriEremua(ref _kilometroakTestua, value);
    }

    public string? TicketArgazkiBidea
    {
        get => _ticketArgazkiBidea;
        set => EzarriEremua(ref _ticketArgazkiBidea, value);
    }

    public string? Oharrak
    {
        get => _oharrak;
        set => EzarriEremua(ref _oharrak, value);
    }

    public ICommand KargatuKomandoa { get; }
    public ICommand GordeKomandoa { get; }
    public ICommand GarbituKomandoa { get; }
    public ICommand TicketAukeratuKomandoa { get; }
    public ICommand TicketGarbituKomandoa { get; }

    public GastuaGehituIkuspegiModeloa()
    {
        KargatuKomandoa = new Command(async () => await KargatuAsync());
        GordeKomandoa = new Command(async () => await GordeAsync());
        GarbituKomandoa = new Command(Garbitu);
        TicketAukeratuKomandoa = new Command(async () => await TicketAukeratuAsync());
        TicketGarbituKomandoa = new Command(TicketGarbitu);

        _ = KargatuAsync();
    }

    private async Task KargatuAsync()
    {
        if (KargatzenAriDa) return;

        try
        {
            KargatzenAriDa = true;
            ErroreMezua = null;
            ArrakastaMezua = null;

            string? erabiltzaileId = _saioaZerbitzua.EskatuErabiltzaileId();
            List<BidaiaTxostena> txostenak = await _zerbitzua.IrakurriTxostenakAsync(erabiltzaileId);
            List<GastuKontzeptua> kontzeptuak = await _zerbitzua.IrakurriKontzeptuakAsync();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                TxostenAukerak.Clear();
                foreach (BidaiaTxostena txostena in txostenak)
                {
                    TxostenAukerak.Add(new TxostenAukera
                    {
                        TxostenId = txostena.TxostenId,
                        Etiketa = SortuTxostenEtiketa(txostena)
                    });
                }

                Kontzeptuak.Clear();
                foreach (GastuKontzeptua kontzeptua in kontzeptuak)
                {
                    Kontzeptuak.Add(kontzeptua);
                }

                // Aukerarik ez badago, erabiltzaileak aukeratu beharko du.
                if (TxostenAukerak.Count == 1)
                {
                    SelectedTxostenAukera = TxostenAukerak[0];
                }

                if (Kontzeptuak.Count == 1)
                {
                    SelectedKontzeptua = Kontzeptuak[0];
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

    private async Task GordeAsync()
    {
        if (KargatzenAriDa) return;

        try
        {
            KargatzenAriDa = true;
            ErroreMezua = null;
            ArrakastaMezua = null;

            if (string.IsNullOrWhiteSpace(TxostenId))
            {
                ErroreMezua = "Txostena aukeratu behar da.";
                return;
            }

            if (KategoriaId <= 0)
            {
                ErroreMezua = "Kategoria aukeratu behar da.";
                return;
            }

            // UI -> DB mapaketa (zutabe izenak Euskaraz daude, eta berdin erabiltzen ditugu).
            GastuLerroa gastua = new();

            // GastuId: GastuLerroak taulako PK (string). Aplikazioan GUID batekin sortzen dugu.
            gastua.GastuId = Guid.NewGuid().ToString("N");

            // TxostenId: GastuLerroak.TxostenId (BidaiaTxostenak FK). UI-n aukeratzen da.
            gastua.TxostenId = TxostenId?.Trim() ?? string.Empty;

            // KategoriaId: GastuLerroak.KategoriaId (GastuKontzeptuak FK). UI-n aukeratzen da.
            gastua.KategoriaId = KategoriaId;

            // GastuData: GastuLerroak.GastuData (TEXT). Hemen ISO-8601 formatuan gordetzen dugu.
            gastua.GastuData = GastuData.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            // GarraioBidea: GastuLerroak.GarraioBidea (TEXT, NULL). Aplikazioan aukerakoa da.
            gastua.GarraioBidea = string.IsNullOrWhiteSpace(GarraioBidea) ? null : GarraioBidea.Trim();

            // Zenbatekoa_Guztira: GastuLerroak.Zenbatekoa_Guztira (REAL). UI-n testua da, hemen double-ra bihurtzen da.
            gastua.Zenbatekoa_Guztira = IrakurriDouble(Zenbatekoa_Guztira);

            // Kilometroak: GastuLerroak.Kilometroak (INTEGER). UI-n testua da, hemen int-ra bihurtzen da.
            gastua.Kilometroak = IrakurriInt(Kilometroak);

            // TicketArgazkiBidea: GastuLerroak.TicketArgazkiBidea (TEXT, NULL). Ticketaren fitxategi-bidea.
            // Optimizazioa: erabiltzaileak ez du biderik idatzi behar; aukeratutako fitxategia AppData-ra kopiatzen dugu.
            string? ticketJatorrizkoa = string.IsNullOrWhiteSpace(TicketArgazkiBidea) ? null : TicketArgazkiBidea.Trim();
            gastua.TicketArgazkiBidea = await KopiatuTicketFitxategiaAsync(ticketJatorrizkoa, gastua.GastuId);

            // Oharrak: GastuLerroak.Oharrak (TEXT, NULL). Erabiltzailearen ohar libreak.
            gastua.Oharrak = string.IsNullOrWhiteSpace(Oharrak) ? null : Oharrak.Trim();

            // KontzeptuId: GastuLerroak.KontzeptuId (INTEGER, NULL). Eskeman dago, baina UI-n ez dugu derrigortzen.
            gastua.KontzeptuId = null;

            await _zerbitzua.GehituGastuLerroaAsync(gastua);

            ArrakastaMezua = "Gordeta.";
            Garbitu();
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

    private void Garbitu()
    {
        GastuData = DateTime.Today;
        GarraioBidea = null;
        Zenbatekoa_Guztira = "0";
        Kilometroak = "0";
        TicketArgazkiBidea = null;
        Oharrak = null;
    }

    private void TicketGarbitu()
    {
        TicketArgazkiBidea = null;
    }

    private async Task TicketAukeratuAsync()
    {
        if (KargatzenAriDa) return;

        try
        {
            KargatzenAriDa = true;
            ErroreMezua = null;
            ArrakastaMezua = null;

            // TicketArgazkiBidea: GastuLerroak.TicketArgazkiBidea (TEXT, NULL).
            // Hemen erabiltzaileak fitxategia aukeratzen du eta bidea automatikoki betetzen da.
            PickOptions aukerak = new()
            {
                PickerTitle = "Aukeratu ticket-aren argazkia",
                FileTypes = FilePickerFileType.Images
            };

            FileResult? fitxategia = await FilePicker.Default.PickAsync(aukerak);
            if (fitxategia is null) return;

            TicketArgazkiBidea = fitxategia.FullPath;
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

    private static string SortuTxostenEtiketa(BidaiaTxostena txostena)
    {
        // UI-n ez dugu TxostenId erakutsi nahi; informazio erabilgarria ematen dugu.
        string helmuga = string.IsNullOrWhiteSpace(txostena.Helmuga) ? "Helmuga ezezaguna" : txostena.Helmuga.Trim();
        string hasiera = string.IsNullOrWhiteSpace(txostena.HasieraData) ? "?" : txostena.HasieraData.Trim();
        string amaiera = string.IsNullOrWhiteSpace(txostena.AmaieraData) ? "?" : txostena.AmaieraData.Trim();
        return $"{helmuga} • {hasiera} → {amaiera}";
    }

    private static async Task<string?> KopiatuTicketFitxategiaAsync(string? jatorrizkoBidea, string gastuId)
    {
        if (string.IsNullOrWhiteSpace(jatorrizkoBidea)) return null;
        if (!File.Exists(jatorrizkoBidea)) return null;
        if (string.IsNullOrWhiteSpace(gastuId)) return null;

        try
        {
            string helmugaKarpeta = Path.Combine(FileSystem.AppDataDirectory, "Ticketak");
            Directory.CreateDirectory(helmugaKarpeta);

            string luzapena = Path.GetExtension(jatorrizkoBidea);
            if (string.IsNullOrWhiteSpace(luzapena)) luzapena = ".jpg";

            string helmugaFitxategia = Path.Combine(helmugaKarpeta, $"{gastuId}{luzapena}");
            File.Copy(jatorrizkoBidea, helmugaFitxategia, overwrite: true);
            return helmugaFitxategia;
        }
        catch
        {
            // Ezin bada kopiatu, jatorrizko bidea gordetzen dugu, DB eskema ukitu gabe.
            return jatorrizkoBidea;
        }
    }

    private static int IrakurriInt(string? testua)
    {
        if (string.IsNullOrWhiteSpace(testua)) return 0;
        return int.TryParse(testua.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int balioa) ? balioa : 0;
    }

    private static double IrakurriDouble(string? testua)
    {
        if (string.IsNullOrWhiteSpace(testua)) return 0;

        // Dezimalen koma/puntua nahasketak saihesteko, lehenik InvariantCulture eta gero uneko kultura.
        string garbitua = testua.Trim();
        if (double.TryParse(garbitua, NumberStyles.Float, CultureInfo.InvariantCulture, out double balioaInvariant)) return balioaInvariant;
        return double.TryParse(garbitua, NumberStyles.Float, CultureInfo.CurrentCulture, out double balioa) ? balioa : 0;
    }
}


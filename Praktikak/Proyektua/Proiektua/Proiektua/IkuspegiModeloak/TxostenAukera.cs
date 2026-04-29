namespace Proiektua.IkuspegiModeloak;

/// <summary>
/// Txosten bat UI-n erakusteko eredua (TxostenId ez erakusteko).
/// Zergatik: erabiltzaileak "ID" sartu/ikusi gabe aukeratu dezan, baina DB-rako TxostenId erabiliz.
/// </summary>
public sealed class TxostenAukera
{
    public string TxostenId { get; set; } = string.Empty;

    public string Etiketa { get; set; } = string.Empty;
}


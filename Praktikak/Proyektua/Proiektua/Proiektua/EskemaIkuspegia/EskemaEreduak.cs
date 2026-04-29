using System.Collections.ObjectModel;

namespace Proiektua.EskemaIkuspegia;

/// <summary>
/// Taula baten eskema UI-n erakusteko eredua.
/// </summary>
public sealed class TaulaEskema
{
    public string TaulaIzena { get; init; } = string.Empty;
    public ObservableCollection<ZutabeEskema> Zutabeak { get; } = new();
}

/// <summary>
/// Zutabe baten xehetasunak UI-n erakusteko eredua.
/// </summary>
public sealed class ZutabeEskema
{
    public string ZutabeIzena { get; init; } = string.Empty;
    public string ZutabeMota { get; init; } = string.Empty;
    public bool GakoaDa { get; init; }
}


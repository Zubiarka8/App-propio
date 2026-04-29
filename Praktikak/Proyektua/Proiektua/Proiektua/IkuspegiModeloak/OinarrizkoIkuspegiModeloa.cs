using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Proiektua.IkuspegiModeloak;

/// <summary>
/// MVVM ereduan PropertyChanged kudeatzeko oinarria.
/// Zergatik: ikuspegiek (XAML) ViewModel-eko propietateen aldaketak automatikoki ikus ditzaten.
/// </summary>
public abstract class OinarrizkoIkuspegiModeloa : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void AldaketaJakinarazi([CallerMemberName] string? propietatea = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propietatea));
    }

    protected bool EzarriEremua<T>(ref T eremua, T balioa, [CallerMemberName] string? propietatea = null)
    {
        if (EqualityComparer<T>.Default.Equals(eremua, balioa)) return false;
        eremua = balioa;
        AldaketaJakinarazi(propietatea);
        return true;
    }
}


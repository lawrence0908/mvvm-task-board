using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaskBoard.Core.Mvvm;

/// <summary>
/// The base class for objects the UI binds to. It raises change notifications
/// so the UI refreshes when a property changes.
/// </summary>
public abstract class ObservableObject : INotifyPropertyChanged
{
    /// <summary>
    /// Occurs when a property value changes. The WPF binding engine subscribes to this event.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Raises <see cref="PropertyChanged"/> for one property.
    /// </summary>
    /// <param name="propertyName">The name of the property that changed. The compiler fills it in from the caller.</param>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        // Notify every subscriber that this property changed.
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Sets a field to a new value and notifies the UI, but only when the value really changed.
    /// </summary>
    /// <typeparam name="T">The type of the property.</typeparam>
    /// <param name="field">The backing field, passed by reference so this method can change it.</param>
    /// <param name="value">The new value.</param>
    /// <param name="propertyName">The name of the property that changed. The compiler fills it in from the caller.</param>
    /// <returns><c>true</c> when the value changed; otherwise <c>false</c>.</returns>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        // Return false when the new value equals the current value.
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        // Store the new value in the caller's backing field (this works because field is a ref).
        field = value;

        // Notify the UI after the field holds the new value, so anything that reads it sees the update.
        OnPropertyChanged(propertyName);

        return true;
    }
}

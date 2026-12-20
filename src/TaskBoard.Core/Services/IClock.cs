namespace TaskBoard.Core.Services;

/// <summary>
/// Supplies the current time.
/// </summary>
/// <remarks>
/// Code asks this interface for the time instead of calling <see cref="DateTime.Now"/>
/// directly, so tests can supply a fixed time.
/// </remarks>
public interface IClock
{
    /// <summary>
    /// Gets the current local date and time.
    /// </summary>
    DateTime Now { get; }
}

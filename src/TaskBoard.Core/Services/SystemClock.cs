namespace TaskBoard.Core.Services;

/// <summary>
/// The real clock, which reads the time from the operating system.
/// </summary>
public class SystemClock : IClock
{
    /// <summary>
    /// Gets the current local date and time from the system.
    /// </summary>
    public DateTime Now => DateTime.Now;
}

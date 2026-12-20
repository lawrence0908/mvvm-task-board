namespace TaskBoard.Core.Services;

// Lets code ask "what time is it?" without calling DateTime.Now directly,
// so tests can supply a fixed time.
public interface IClock
{
    DateTime Now { get; }
}

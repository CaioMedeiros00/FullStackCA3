using DriveNow.Models;

namespace DriveNow.State;

// One notification: unique Id, text, type (colour) and creation time.
public sealed record ToastMessage(Guid Id, string Message, AlertType Type, DateTime CreatedAt);

/// <summary>Queues toast notifications that are shown by the ToastContainer component.</summary>
public class ToastService
{
    // Toasts currently on screen.
    private readonly List<ToastMessage> _toasts = [];
    // How long a toast stays visible before disappearing automatically.
    private static readonly TimeSpan DisplayTime = TimeSpan.FromSeconds(4);

    // Raised when a toast is added or removed so ToastContainer can re-render.
    public event Action? OnChange;

    public IReadOnlyList<ToastMessage> Toasts => _toasts;

    // Convenience helpers, one per notification type.
    public void ShowSuccess(string message) => Show(message, AlertType.Success);
    public void ShowError(string message) => Show(message, AlertType.Danger);
    public void ShowInfo(string message) => Show(message, AlertType.Info);
    public void ShowWarning(string message) => Show(message, AlertType.Warning);

    // Adds a toast and schedules its automatic removal.
    public void Show(string message, AlertType type)
    {
        var toast = new ToastMessage(Guid.NewGuid(), message, type, DateTime.Now);
        _toasts.Add(toast);
        OnChange?.Invoke();
        _ = RemoveAfterDelayAsync(toast.Id);
    }

    // Removes a toast (on dismiss click or when the timer expires).
    public void Remove(Guid id)
    {
        if (_toasts.RemoveAll(t => t.Id == id) > 0)
        {
            OnChange?.Invoke();
        }
    }

    // Waits for DisplayTime, then removes the toast.
    private async Task RemoveAfterDelayAsync(Guid id)
    {
        await Task.Delay(DisplayTime);
        Remove(id);
    }
}

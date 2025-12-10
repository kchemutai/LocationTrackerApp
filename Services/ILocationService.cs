namespace LocationTrackerApp.Services;

/// <summary>
/// Interface for location tracking services
/// </summary>
public interface ILocationService
{
    /// <summary>
    /// Starts tracking the user's location
    /// </summary>
    Task StartTrackingAsync();

    /// <summary>
    /// Stops tracking the user's location
    /// </summary>
    void StopTracking();

    /// <summary>
    /// Indicates whether location tracking is currently active
    /// </summary>
    bool IsTracking { get; }

    /// <summary>
    /// Event raised when a new location is received
    /// </summary>
    event EventHandler<Location>? LocationChanged;
}

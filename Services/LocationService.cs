namespace LocationTrackerApp.Services;

/// <summary>
/// Handles location tracking using device GPS
/// </summary>
public class LocationService : ILocationService
{
    private CancellationTokenSource? _cts;
    private bool _isTracking;

    /// <summary>
    /// Event raised when location changes
    /// </summary>
    public event EventHandler<Location>? LocationChanged;

    /// <summary>
    /// Gets whether tracking is currently active
    /// </summary>
    public bool IsTracking => _isTracking;

    /// <summary>
    /// Starts continuous location tracking
    /// </summary>
    public async Task StartTrackingAsync()
    {
        if (_isTracking)
            return;

        try
        {
            // Request location permissions
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert(
                        "Permission Denied",
                        "Location permission is required for this app to function.",
                        "OK");
                }
                return;
            }

            _isTracking = true;
            _cts = new CancellationTokenSource();

            // Start tracking loop
            await TrackLocationAsync(_cts.Token);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error starting location tracking: {ex.Message}");
            _isTracking = false;
        }
    }

    /// <summary>
    /// Stops location tracking
    /// </summary>
    public void StopTracking()
    {
        if (!_isTracking)
            return;

        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
        _isTracking = false;
    }

    /// <summary>
    /// Continuously tracks location and raises events
    /// </summary>
    private async Task TrackLocationAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10));
                var location = await Geolocation.GetLocationAsync(request, cancellationToken);

                if (location != null)
                {
                    LocationChanged?.Invoke(this, location);
                }

                // Wait before next update (update every 5 seconds)
                await Task.Delay(5000, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                // Expected when stopping
                break;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting location: {ex.Message}");
                await Task.Delay(5000, cancellationToken);
            }
        }
    }
}

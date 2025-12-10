using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocationTrackerApp.Models;
using LocationTrackerApp.Services;
using System.Collections.ObjectModel;

namespace LocationTrackerApp.ViewModels;

/// <summary>
/// ViewModel for the main page handling location tracking logic
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly ILocationService _locationService;
    private readonly DatabaseService _databaseService;

    [ObservableProperty]
    private bool _isTracking;

    [ObservableProperty]
    private string _trackingButtonText = "Start Tracking";

    [ObservableProperty]
    private int _locationCount;

    [ObservableProperty]
    private string _statusMessage = "Ready to track";

    [ObservableProperty]
    private ObservableCollection<LocationPoint> _locationPoints = new();

    /// <summary>
    /// Initializes the view model with required services
    /// </summary>
    public MainViewModel(ILocationService locationService, DatabaseService databaseService)
    {
        _locationService = locationService;
        _databaseService = databaseService;
        _locationService.LocationChanged += OnLocationChanged;
        
        // Load existing locations
        LoadLocationsAsync();
    }

    /// <summary>
    /// Loads all saved locations from the database
    /// </summary>
    private async void LoadLocationsAsync()
    {
        try
        {
            var locations = await _databaseService.GetAllLocationsAsync();
            LocationPoints = new ObservableCollection<LocationPoint>(locations);
            LocationCount = locations.Count;
            StatusMessage = $"Loaded {LocationCount} location points";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error loading locations: {ex.Message}";
        }
    }

    /// <summary>
    /// Toggles location tracking on/off
    /// </summary>
    [RelayCommand]
    private async Task ToggleTrackingAsync()
    {
        if (IsTracking)
        {
            _locationService.StopTracking();
            IsTracking = false;
            TrackingButtonText = "Start Tracking";
            StatusMessage = "Tracking stopped";
        }
        else
        {
            await _locationService.StartTrackingAsync();
            if (_locationService.IsTracking)
            {
                IsTracking = true;
                TrackingButtonText = "Stop Tracking";
                StatusMessage = "Tracking active...";
            }
        }
    }

    /// <summary>
    /// Clears all saved location data
    /// </summary>
    [RelayCommand]
    private async Task ClearDataAsync()
    {
        try
        {
            await _databaseService.ClearAllLocationsAsync();
            LocationPoints.Clear();
            LocationCount = 0;
            StatusMessage = "All data cleared";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error clearing data: {ex.Message}";
        }
    }

    /// <summary>
    /// Handles location change events from the location service
    /// </summary>
    private async void OnLocationChanged(object? sender, Location location)
    {
        try
        {
            var locationPoint = new LocationPoint
            {
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Accuracy = location.Accuracy ?? 0,
                Timestamp = DateTime.UtcNow
            };

            await _databaseService.SaveLocationAsync(locationPoint);
            
            // Update UI on main thread
            MainThread.BeginInvokeOnMainThread(() =>
            {
                LocationPoints.Add(locationPoint);
                LocationCount = LocationPoints.Count;
                StatusMessage = $"Location saved: {location.Latitude:F6}, {location.Longitude:F6}";
            });
        }
        catch (Exception ex)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                StatusMessage = $"Error saving location: {ex.Message}";
            });
        }
    }
}

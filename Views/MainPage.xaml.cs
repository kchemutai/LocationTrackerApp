using LocationTrackerApp.ViewModels;
using LocationTrackerApp.Controls;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using System.Linq;

namespace LocationTrackerApp.Views;

/// <summary>
/// Main page displaying the map and location tracking controls
/// </summary>
public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;
    private HeatMapOverlay? _heatMapOverlay;

    /// <summary>
    /// Initializes the main page with its view model
    /// </summary>
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;

        // Subscribe to location updates
        _viewModel.LocationPoints.CollectionChanged += LocationPoints_CollectionChanged;

        // Initialize map position (San Francisco Bay Area as default)
        MapView.MoveToRegion(MapSpan.FromCenterAndRadius(
            new Location(37.7749, -122.4194),
            Distance.FromMiles(10)));

        // Add heat map overlay
        _heatMapOverlay = new HeatMapOverlay();
        MapView.MapElements.Add(_heatMapOverlay);

        // Load existing points
        UpdateHeatMap();
    }

    /// <summary>
    /// Handles changes to the location points collection
    /// </summary>
    private void LocationPoints_CollectionChanged(object? sender, 
        System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        UpdateHeatMap();
        
        // Move map to latest location
        if (e.NewItems != null && e.NewItems.Count > 0)
        {
            var latestPoint = e.NewItems[0] as LocationTrackerApp.Models.LocationPoint;
            if (latestPoint != null)
            {
                MapView.MoveToRegion(MapSpan.FromCenterAndRadius(
                    new Location(latestPoint.Latitude, latestPoint.Longitude),
                    Distance.FromMiles(0.5)));
            }
        }
    }

    /// <summary>
    /// Updates the heat map with current location points
    /// </summary>
    private void UpdateHeatMap()
    {
        if (_heatMapOverlay == null)
            return;

        var locations = _viewModel.LocationPoints
            .Select(p => new Location(p.Latitude, p.Longitude))
            .ToList();

        _heatMapOverlay.UpdateLocations(locations);
    }
}

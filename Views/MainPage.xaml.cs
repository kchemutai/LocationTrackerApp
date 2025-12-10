using LocationTrackerApp.ViewModels;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using System.Linq;

namespace LocationTrackerApp.Views;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;

        _viewModel.LocationPoints.CollectionChanged += LocationPoints_CollectionChanged;

        MapView.MoveToRegion(MapSpan.FromCenterAndRadius(
            new Location(37.7749, -122.4194),
            Distance.FromMiles(2)));
    }

    private void LocationPoints_CollectionChanged(object? sender, 
        System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        UpdateMap();
        
        if (e.NewItems != null && e.NewItems.Count > 0)
        {
            var latestPoint = e.NewItems[0] as LocationTrackerApp.Models.LocationPoint;
            if (latestPoint != null)
            {
                MapView.MoveToRegion(MapSpan.FromCenterAndRadius(
                    new Location(latestPoint.Latitude, latestPoint.Longitude),
                    Distance.FromMeters(500)));
            }
        }
    }

    private void UpdateMap()
    {
        MapView.MapElements.Clear();

        if (_viewModel.LocationPoints.Count == 0)
            return;

        var points = _viewModel.LocationPoints.OrderBy(p => p.Timestamp).ToList();

        System.Diagnostics.Debug.WriteLine($"Drawing {points.Count} points on map");

        // Calculate density
        var densityMap = CalculateDensity(points);

        // Draw path line FIRST (so it's under the circles)
        if (points.Count > 1)
        {
            var polyline = new Polyline
            {
                StrokeColor = Colors.Blue,
                StrokeWidth = 6
            };

            foreach (var point in points)
            {
                polyline.Geopath.Add(new Location(point.Latitude, point.Longitude));
            }

            MapView.MapElements.Add(polyline);
            System.Diagnostics.Debug.WriteLine($"Added polyline with {polyline.Geopath.Count} points");
        }

        // Draw circles for each point
        foreach (var point in points)
        {
            var density = densityMap[point];
            var location = new Location(point.Latitude, point.Longitude);

            // Large solid circle (very visible)
            var circle = new Circle
            {
                Center = location,
                Radius = Distance.FromMeters(50),
                StrokeColor = GetHeatColor(density),
                FillColor = GetHeatColor(density).WithAlpha(0.6f),
                StrokeWidth = 3
            };

            MapView.MapElements.Add(circle);
            System.Diagnostics.Debug.WriteLine($"Added circle at {location.Latitude}, {location.Longitude}");
        }

        // Zoom to fit all points
        if (points.Count > 0)
        {
            var minLat = points.Min(p => p.Latitude);
            var maxLat = points.Max(p => p.Latitude);
            var minLon = points.Min(p => p.Longitude);
            var maxLon = points.Max(p => p.Longitude);

            var centerLat = (minLat + maxLat) / 2;
            var centerLon = (minLon + maxLon) / 2;
            
            var latDelta = Math.Abs(maxLat - minLat);
            var lonDelta = Math.Abs(maxLon - minLon);
            var delta = Math.Max(latDelta, lonDelta);

            if (delta < 0.01) delta = 0.01;

            MapView.MoveToRegion(new MapSpan(
                new Location(centerLat, centerLon),
                delta * 2,
                delta * 2));
        }
    }

    private Dictionary<LocationTrackerApp.Models.LocationPoint, double> CalculateDensity(
        List<LocationTrackerApp.Models.LocationPoint> points)
    {
        var densityMap = new Dictionary<LocationTrackerApp.Models.LocationPoint, double>();
        const double radiusKm = 0.1;

        foreach (var point in points)
        {
            double density = 0;
            foreach (var other in points)
            {
                var distance = CalculateDistance(
                    point.Latitude, point.Longitude,
                    other.Latitude, other.Longitude);
                
                if (distance <= radiusKm)
                {
                    density += 1.0 - (distance / radiusKm);
                }
            }
            densityMap[point] = density;
        }

        return densityMap;
    }

    private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private Color GetHeatColor(double density)
    {
        var normalized = Math.Min(density / 5.0, 1.0);

        if (normalized < 0.2)
            return Colors.Blue;
        else if (normalized < 0.4)
            return Colors.Cyan;
        else if (normalized < 0.6)
            return Colors.Green;
        else if (normalized < 0.8)
            return Colors.Orange;
        else
            return Colors.Red;
    }
}
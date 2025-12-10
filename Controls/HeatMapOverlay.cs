using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Maps;

namespace LocationTrackerApp.Controls;

/// <summary>
/// Custom map element that renders a heat map overlay
/// </summary>
public class HeatMapOverlay : MapElement
{
    private List<Location> _locations = new();
    private const int HeatMapRadius = 50; // pixels
    private const double IntensityFactor = 0.7;

    /// <summary>
    /// Updates the locations used to generate the heat map
    /// </summary>
    public void UpdateLocations(List<Location> locations)
    {
        _locations = locations ?? new List<Location>();
    }

    /// <summary>
    /// Gets a heat map color based on intensity
    /// </summary>
    private Color GetHeatColor(double intensity, float alpha)
    {
        // Heat map color scale: cool (blue) to hot (red)
        if (intensity < 0.25)
        {
            // Blue to Cyan
            return Color.FromRgba(0, 0, 255, alpha * 0.3f);
        }
        else if (intensity < 0.5)
        {
            // Cyan to Green
            return Color.FromRgba(0, 255, 255, alpha * 0.4f);
        }
        else if (intensity < 0.75)
        {
            // Green to Yellow
            return Color.FromRgba(255, 255, 0, alpha * 0.5f);
        }
        else
        {
            // Yellow to Red
            return Color.FromRgba(255, 0, 0, alpha * 0.6f);
        }
    }
}

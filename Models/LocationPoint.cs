using SQLite;

namespace LocationTrackerApp.Models;

/// <summary>
/// Represents a geographical location point with timestamp
/// </summary>
[Table("LocationPoints")]
public class LocationPoint
{
    /// <summary>
    /// Primary key for the database record
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// Latitude coordinate
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Longitude coordinate
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Timestamp when the location was recorded
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Accuracy of the location reading in meters
    /// </summary>
    public double Accuracy { get; set; }

    /// <summary>
    /// Creates a new instance with the current timestamp
    /// </summary>
    public LocationPoint()
    {
        Timestamp = DateTime.UtcNow;
    }
}

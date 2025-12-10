using SQLite;
using LocationTrackerApp.Models;

namespace LocationTrackerApp.Services;

/// <summary>
/// Manages SQLite database operations for location data
/// </summary>
public class DatabaseService
{
    private SQLiteAsyncConnection? _database;
    private readonly string _dbPath;

    /// <summary>
    /// Initializes the database service with the specified path
    /// </summary>
    public DatabaseService(string dbPath)
    {
        _dbPath = dbPath;
    }

    /// <summary>
    /// Initializes the database connection and creates tables
    /// </summary>
    private async Task InitAsync()
    {
        if (_database != null)
            return;

        _database = new SQLiteAsyncConnection(_dbPath);
        await _database.CreateTableAsync<LocationPoint>();
    }

    /// <summary>
    /// Saves a location point to the database
    /// </summary>
    public async Task<int> SaveLocationAsync(LocationPoint location)
    {
        await InitAsync();
        return await _database!.InsertAsync(location);
    }

    /// <summary>
    /// Retrieves all location points from the database
    /// </summary>
    public async Task<List<LocationPoint>> GetAllLocationsAsync()
    {
        await InitAsync();
        return await _database!.Table<LocationPoint>()
            .OrderBy(l => l.Timestamp)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves location points within a date range
    /// </summary>
    public async Task<List<LocationPoint>> GetLocationsByDateRangeAsync(DateTime start, DateTime end)
    {
        await InitAsync();
        return await _database!.Table<LocationPoint>()
            .Where(l => l.Timestamp >= start && l.Timestamp <= end)
            .OrderBy(l => l.Timestamp)
            .ToListAsync();
    }

    /// <summary>
    /// Deletes all location points from the database
    /// </summary>
    public async Task<int> ClearAllLocationsAsync()
    {
        await InitAsync();
        return await _database!.DeleteAllAsync<LocationPoint>();
    }

    /// <summary>
    /// Gets the total count of location points
    /// </summary>
    public async Task<int> GetLocationCountAsync()
    {
        await InitAsync();
        return await _database!.Table<LocationPoint>().CountAsync();
    }
}

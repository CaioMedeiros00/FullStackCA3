using DriveNow.Models;

namespace DriveNow.Services;

/// <summary>Talks to the Locations API. Read-only by design: no create/edit/delete.</summary>
public class LocationService(HttpClient http, ILogger<LocationService> logger) : ApiServiceBase(http, logger)
{
    // Relative path appended to the HttpClient BaseAddress configured in Program.cs.
    private const string Endpoint = "locations";

    // GET /locations - returns every rental office.
    public Task<ServiceResult<List<Location>>> GetLocationsAsync() => GetAsync<List<Location>>(Endpoint);

    // GET /locations/{id} - returns one location, falling back to the list if needed (see below).
    public async Task<ServiceResult<Location>> GetLocationAsync(int id)
    {
        var result = await GetAsync<Location>($"{Endpoint}/{id}");
        if (result.Success || !result.IsNotFound)
        {
            return result;
        }

        // The details endpoint may not be available on every API version (egolance.com
        // currently returns 404 for it), so fall back to finding the location in the list.
        var all = await GetLocationsAsync();
        if (!all.Success)
        {
            return ServiceResult<Location>.Fail(all.ErrorMessage ?? "Could not load the location.", all.StatusCode);
        }

        var match = all.Data?.FirstOrDefault(l => l.Id == id);
        return match is not null
            ? ServiceResult<Location>.Ok(match)
            : ServiceResult<Location>.Fail($"There is no location with ID {id}.", 404);
    }
}

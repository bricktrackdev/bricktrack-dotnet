using BrickTrack;

using var client = new BrickTrackClient(); // reads BRICKTRACK_API_KEY
var response = await client.SearchSetsAsync(new SearchSetsParams { Query = "millennium falcon" });
Console.WriteLine(response.Json);

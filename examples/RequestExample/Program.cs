using BrickTrack;

using var client = new BrickTrackClient(); // reads BRICKTRACK_API_KEY
try
{
    var response = await client.RequestAsync("GET", "/account");
    Console.WriteLine(response.Text);
}
catch (BrickTrackApiException exception)
{
    Console.Error.WriteLine($"HTTP {exception.StatusCode}: {exception.Message}");
}

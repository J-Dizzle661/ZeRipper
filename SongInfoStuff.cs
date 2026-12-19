
using Windows.Media.Control;

// Use: playback.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Paused
// To determin when the playback is paused
class SongInfoStuff
{
    public static async Task songInfo()
    {
        var manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();

        var session = manager.GetCurrentSession();
        if (session != null)
        {

            var media = await session.TryGetMediaPropertiesAsync();
            var playback = session.GetPlaybackInfo();
            var timeline = session.GetTimelineProperties();

            Console.WriteLine($"Title: {media.Title}");
            Console.WriteLine($"Artist: {media.Artist}");
            Console.WriteLine($"Album: {media.AlbumTitle}");
            Console.WriteLine($"Status: {playback.PlaybackStatus}");
            Console.WriteLine($"Position: {timeline.Position}");
            Console.WriteLine($"Duration: {timeline.EndTime}");


        }
    }

}
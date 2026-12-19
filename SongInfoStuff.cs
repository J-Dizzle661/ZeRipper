using Windows.Media.Control;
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

            while (playback.PlaybackStatus != GlobalSystemMediaTransportControlsSessionPlaybackStatus.Paused){
                Console.WriteLine($"Title: {media.Title}");
                Console.WriteLine($"Artist: {media.Artist}");
                Console.WriteLine($"Album: {media.AlbumTitle}");
                Console.WriteLine($"Status: {playback.PlaybackStatus}");
                Console.WriteLine($"Position: {timeline.Position}");
                Console.WriteLine($"Duration: {timeline.EndTime}");
                playback = session.GetPlaybackInfo();
            }

        }
    }

}

using Windows.Media.Control;

// Use: playback.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Paused
// To determin when the playback is paused
class SongInfoStuff
{
    //static GlobalSystemMediaTransportControlsSessionPlaybackInfo? currentPlaybackStatus;
    public static async Task songInfo()
    {
        var manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        var session = manager.GetCurrentSession();
        
        if (session != null)
        {
            string lastTrackKey = "";
            var playback = session.GetPlaybackInfo();
            do
            {
                var media = await session.TryGetMediaPropertiesAsync();
                var timeline = session.GetTimelineProperties();
                string trackKey = $"{media.Title}|{media.Artist}|{media.AlbumTitle}";

                if (trackKey == lastTrackKey)
                {
                }
                else
                {
                    Console.WriteLine($"Title: {media.Title}");
                    Console.WriteLine($"Artist: {media.Artist}");
                    Console.WriteLine($"Album: {media.AlbumTitle}");
                    Console.WriteLine($"Status: {playback.PlaybackStatus}");
                    Console.WriteLine($"Position: {timeline.Position}");
                    Console.WriteLine($"Duration: {timeline.EndTime}");
                    playback = session.GetPlaybackInfo();
                    lastTrackKey = trackKey;
                }
            }
            //fix this later 
            while (true);


        }
        else
        {
            Console.WriteLine("No media session detected");
        }
    }

}
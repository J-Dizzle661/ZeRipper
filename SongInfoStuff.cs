namespace ZeRipper;

using System.IO;
using Windows.Storage.Streams;
using Windows.Media.Control;
using Windows.UI.StartScreen;
using System.Linq.Expressions;

// Use: playback.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Paused
// To determin when the playback is paused
class SongInfoStuff
{
    public static string? GetArtist(string filePath)
    {
        using var file = TagLib.File.Create(filePath);

        return file.Tag.Performers?
            .FirstOrDefault();
    }
    public static string MakeSafeFileName(string name)
    {
        foreach (char invalidCharacter in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(invalidCharacter, '_');
        }

        name = name.Trim().TrimEnd('.');

        return string.IsNullOrWhiteSpace(name)
            ? "Untitled"
            : name;
    }
    //static GlobalSystemMediaTransportControlsSessionPlaybackInfo? currentPlaybackStatus;
    public static async Task songInfo()
    {
        var manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        var session = manager.GetCurrentSession();

        if (session != null)
        {

            string lastTrackKey = "";
            string trackKey;
            TimeSpan lastRemainingTime = new TimeSpan();
            var playback = session.GetPlaybackInfo();
            bool playing;
            bool rewinded;
            double remainingTime;
            CapturedAudio capturedAudio;
            playing = await session.TryPlayAsync();
            GlobalSystemMediaTransportControlsSessionMediaProperties media;
            GlobalSystemMediaTransportControlsSessionTimelineProperties timeline;

            do
            {
            start:
                await Task.Delay(250);
                media = await session.TryGetMediaPropertiesAsync();
                timeline = session.GetTimelineProperties();
                trackKey = $"{media.Title}|{media.Artist}|{media.AlbumTitle}";

                if (trackKey == lastTrackKey || playing == false)
                {
                }
                else
                {
                    Console.WriteLine($"Title: {media.Title}");
                    Console.WriteLine($"Artist: {media.Artist}");
                    Console.WriteLine($"Album: {media.AlbumTitle}");
                    Console.WriteLine("Status: " + (playing ? "Playing" : "Paused"));
                    Console.WriteLine($"Position: {timeline.Position}");
                    Console.WriteLine($"Duration: {timeline.EndTime}");
                    playback = session.GetPlaybackInfo();
                    timeline = session.GetTimelineProperties();
                    lastTrackKey = trackKey;
                    lastRemainingTime = timeline.EndTime;
                    byte[]? imageBytes = null;
                    string filePath = Path.Combine(Program.folderPath, MakeSafeFileName(media.Title) + ".m4a");
                    if (!File.Exists(filePath) || GetArtist(filePath) != media.Artist)
                    {
                        //Console.WriteLine(MakeSafeFileName(media.Title) + ".m4a");
                        if (media.Thumbnail == null)
                        {
                            using StreamWriter writer = new StreamWriter("FailedThumbnails.txt");
                            writer.WriteLine($"Failed thumbnail with song: {media.Title}");
                        }
                        try
                        {
                            using (var stream = await media.Thumbnail.OpenReadAsync())
                            {
                                int size = checked((int)stream.Size);
                                imageBytes = new byte[size];
                                using (var reader = new DataReader(stream))
                                {
                                    await reader.LoadAsync((uint)size);
                                    reader.ReadBytes(imageBytes);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Thumbnail error: {ex.GetType().Name}");
                            Console.WriteLine($"Message: {ex.Message}");
                        }
                        //await File.WriteAllBytesAsync("album.jpg", imageBytes);
                        //Console.WriteLine("Album art saved as album.jpg");
                        rewinded = await session.TryChangePlaybackPositionAsync(TimeSpan.FromMilliseconds(10).Ticks);
                        if (rewinded)
                        {
                            Console.WriteLine("Rewinded to start of track");
                            timeline = session.GetTimelineProperties();
                            remainingTime = timeline.EndTime.TotalSeconds - TimeSpan.FromMilliseconds(10).TotalSeconds;
                            // if (remainingTime >= 5.0)
                            // { 
                            //     capturedAudio = Recorder.RecordSong(remainingTime); 
                            // }
                            // else
                            // {
                            //     System.Threading.Thread.Sleep((int)Math.Round(remainingTime) * 1000);
                            //     goto start;  
                            // }
                            await Task.Delay(140);
                            capturedAudio = await Recorder.RecordSong(remainingTime);
                            //playOrPause = await session.TryPauseAsync();
                            //if (playOrPause == true)
                            //{
                            await SendEncoderStuff(
                            new string[] { media.Title, media.Artist, media.AlbumTitle },
                            imageBytes,
                            capturedAudio
                            );
                        }
                        else
                        {
                            goto start;
                        }
                        //     Console.WriteLine("Failed to pause playback");
                        // }

                    }
                    else
                    {
                        await session.TrySkipNextAsync();
                    }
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
    //this method allows singInfo() to continue while the audio is being processed
    private static async Task SendEncoderStuff(string[] songInfo, byte[] imageBytes, CapturedAudio capturedAudio)
    {
        await ZeRipper.Program.addSong(songInfo, imageBytes, capturedAudio);
    }

}
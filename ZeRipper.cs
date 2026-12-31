namespace ZeRipper;

using System.Reflection.Metadata;
using TagLib;
class Program
{
    public static string folderPath {get; private set;} = "E:\\ZeMusic\\";
    public static async Task addSong(string[] songInfo, byte[] albumArt, CapturedAudio capturedAudio)
    {
        //later implement correct paths
        await Encoding.EncodeAsAlacAsync(capturedAudio, "E:\\ZeMusic\\" + SongInfoStuff.MakeSafeFileName(songInfo[0]) + ".m4a");

        using (var file = TagLib.File.Create("E:\\ZeMusic\\" + SongInfoStuff.MakeSafeFileName(songInfo[0]) + ".m4a"))
        {
            file.Tag.Title = songInfo[0];
            file.Tag.Performers = new[] { songInfo[1] };
            file.Tag.Album = songInfo[2];

            var cover = new TagLib.Picture(
                new TagLib.ByteVector(albumArt))
                {
                    Type = TagLib.PictureType.FrontCover,
                    Description = "Album Cover"
                };
            file.Tag.Pictures = new TagLib.IPicture[] { cover };
            file.Save();
        }
    }
    
    public static async Task Main()
    {
        string startStop = "";
        //Console.WriteLine("S to start and Q to quit");
        await SongInfoStuff.songInfo();
    }
}

using NAudio.Wave;
public sealed record CapturedAudio(byte[] data, WaveFormat Format);

class Recorder
{
    public static async Task<CapturedAudio> RecordSong(double length)
    {
        // string[] duration = length.Split(':');
        // int hours = int.Parse(duration[0]);
        // int minutes = int.Parse(duration[1]);
        // int seconds = int.Parse(duration[2]);
        // int totalSeconds = (hours * 3600) + (minutes * 60) + seconds;
        var recordingStopped = new TaskCompletionSource<bool>(
        TaskCreationOptions.RunContinuationsAsynchronously);

        using var recorder = new WasapiRecorderBuilder()
            .WithLoopbackCapture()
            .Build();

        WaveFormat waveFormat = recorder.WaveFormat;

        using var audioData = new MemoryStream();

        recorder.DataAvailable += (buffer, flags, devicePosition, qpcPosition) =>
        {
            audioData.Write(buffer);
        };


        recorder.RecordingStopped +=
            (sender, args) =>
            {
                recordingStopped.TrySetResult(true);
            };

        recorder.StartRecording();
        Console.WriteLine("Recording started");
        System.Threading.Thread.Sleep(((int)Math.Round(length) * 1000) - 1);
        recorder.StopRecording();
        await recordingStopped.Task;
        Console.WriteLine("Recording stopped");

        return new CapturedAudio(audioData.ToArray(), waveFormat);

    }
}
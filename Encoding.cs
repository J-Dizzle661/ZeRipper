using System.Diagnostics;
using NAudio.Wave;

class Encoding
{
    public static async Task EncodeAsAlacAsync(
    CapturedAudio recording,
    string outputPath)
    {
        string ffmpegFormat = GetFfmpegFormat(recording.Format);

        using var process = new Process();

        process.StartInfo = new ProcessStartInfo
        {
            FileName = "ffmpeg",
            RedirectStandardInput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        process.StartInfo.ArgumentList.Add("-hide_banner");
        process.StartInfo.ArgumentList.Add("-loglevel");
        process.StartInfo.ArgumentList.Add("error");

        // Describe the raw PCM data being sent through stdin
        process.StartInfo.ArgumentList.Add("-f");
        process.StartInfo.ArgumentList.Add(ffmpegFormat);

        process.StartInfo.ArgumentList.Add("-ar");
        process.StartInfo.ArgumentList.Add(recording.Format.SampleRate.ToString());

        process.StartInfo.ArgumentList.Add("-ac");
        process.StartInfo.ArgumentList.Add(recording.Format.Channels.ToString());

        process.StartInfo.ArgumentList.Add("-i");
        process.StartInfo.ArgumentList.Add("pipe:0");

        // Encode as Apple Lossless inside an M4A container
        process.StartInfo.ArgumentList.Add("-c:a");
        process.StartInfo.ArgumentList.Add("alac");

        process.StartInfo.ArgumentList.Add("-y");
        process.StartInfo.ArgumentList.Add(outputPath);

        process.Start();

        // Begin reading errors so FFmpeg cannot become blocked by a full error buffer
        Task<string> errorTask =
            process.StandardError.ReadToEndAsync();

        // Send the captured PCM bytes to FFmpeg
        await process.StandardInput.BaseStream.WriteAsync(
            recording.data);

        await process.StandardInput.BaseStream.FlushAsync();

        // Closing stdin tells FFmpeg that no more audio is coming
        process.StandardInput.Close();

        await process.WaitForExitAsync();

        string errors = await errorTask;

        if (process.ExitCode != 0)
        {
            throw new Exception(
                $"FFmpeg failed to encode the audio:\n{errors}");
        }
    }

private static string GetFfmpegFormat(WaveFormat format)
{
     // Converts WAVE_FORMAT_EXTENSIBLE into ordinary PCM or IEEE float
    WaveFormat standardFormat = format.AsStandardWaveFormat();

    return standardFormat.Encoding switch
    {
        WaveFormatEncoding.Pcm when standardFormat.BitsPerSample == 8
            => "u8",

        WaveFormatEncoding.Pcm when standardFormat.BitsPerSample == 16
            => "s16le",

        WaveFormatEncoding.Pcm when standardFormat.BitsPerSample == 24
            => "s24le",

        WaveFormatEncoding.Pcm when standardFormat.BitsPerSample == 32
            => "s32le",

        WaveFormatEncoding.IeeeFloat when standardFormat.BitsPerSample == 32
            => "f32le",

        WaveFormatEncoding.IeeeFloat when standardFormat.BitsPerSample == 64
            => "f64le",

        _ => throw new NotSupportedException(
            $"Unsupported audio format: {standardFormat.Encoding}, " +
            $"{standardFormat.BitsPerSample}-bit")
    };
}
}
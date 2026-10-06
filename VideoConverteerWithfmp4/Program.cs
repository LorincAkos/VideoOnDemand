using VideoConverteerWithfmp4.Models;

namespace VideoConverteerWithfmp4
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string ffmpegPath ="ffmpeg";

            string ffprobePath ="ffprobe";

            string inputFile =@"C:\Users\Desktop\Downloads\AnimeRaptors_Radiant_-_20._resz_720p.720.mp4";
            
            string outputDirectory = @"E:\Clips\Final\HLS\5";

            var converter = new HlsTranscodingService(
                ffmpegPath,
                ffprobePath);

            try
            {
                Console.WriteLine("Probing video...");
                Console.WriteLine();

                MediaMetadata metadata =
                    await converter.ProbeMediaAsync(inputFile);

                Console.WriteLine("VIDEO");
                Console.WriteLine("-----");

                if (metadata.Video is not null)
                {
                    Console.WriteLine(
                        $"Resolution: {metadata.Video.Width}x{metadata.Video.Height}");

                    Console.WriteLine(
                        $"FPS: {metadata.Video.FrameRate:F3}");

                    Console.WriteLine(
                        $"Duration: {metadata.Video.Duration}");
                }

                Console.WriteLine();
                Console.WriteLine("AUDIO TRACKS");
                Console.WriteLine("------------");

                foreach (AudioSourceMetadata audio
                         in metadata.AudioTracks)
                {
                    Console.WriteLine(
                        $"Stream: {audio.StreamIndex}");

                    Console.WriteLine(
                        $"Codec: {audio.Codec}");

                    Console.WriteLine(
                        $"Name: {audio.Name}");

                    Console.WriteLine(
                        $"Language: {audio.Language}");

                    Console.WriteLine(
                        $"Channels: {audio.Channels}");

                    Console.WriteLine(
                        $"Sample rate: {audio.SampleRate}");

                    Console.WriteLine(
                        $"Language detected: {audio.LanguageWasDetected}");

                    Console.WriteLine();
                }

                Console.WriteLine(
                    "Starting conversion...");

                Console.WriteLine();

                MovieHlsMetadata package =
                    await converter.CreateMoviePackageAsync(
                        inputFile,
                        outputDirectory);

                Console.WriteLine();
                Console.WriteLine(
                    "Conversion completed successfully.");

                Console.WriteLine();
                Console.WriteLine("VIDEO VARIANTS");
                Console.WriteLine("--------------");

                foreach (HlsVideoVariant video
                         in package.VideoVariants)
                {
                    Console.WriteLine(
                        $"{video.Name}: " +
                        $"{video.Width}x{video.Height}");

                    Console.WriteLine(
                        $"Playlist: {video.PlaylistPath}");

                    Console.WriteLine();
                }

                Console.WriteLine("AUDIO VARIANTS");
                Console.WriteLine("--------------");

                foreach (HlsAudioTrack audio
                         in package.AudioTracks)
                {
                    Console.WriteLine(
                        $"{audio.Name} [{audio.Language}]");

                    Console.WriteLine(
                        $"Default: {audio.IsDefault}");

                    Console.WriteLine(
                        $"Playlist: {audio.PlaylistPath}");

                    Console.WriteLine();
                }

                Console.WriteLine(
                    $"Output folder: {outputDirectory}");
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("ERROR");
                Console.WriteLine("-----");
                Console.WriteLine(ex);
            }
        }
    }
}

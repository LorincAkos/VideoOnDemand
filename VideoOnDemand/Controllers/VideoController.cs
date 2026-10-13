using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Services;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoController(IVideoService videoService) : ControllerBase
    {
        [HttpGet("{videoId}/{**path}")]
        public IActionResult GetHls(string videoId, string? path)
        {
            //Console.WriteLine($"videoId: {videoId}");
            //Console.WriteLine($"path: {path}");

            var result = videoService.GetHlsFile(videoId, path);

            //Console.WriteLine($"Success: {result.Success}");
            //Console.WriteLine($"Error: {result.Error}");
            //Console.WriteLine($"FullPath: {result.FullPath}");

            if (!result.Success)
            {
                return result.Error switch
                {
                    "Invalid path" => BadRequest(result.Error),
                    "Not found" => NotFound(),
                    _ => BadRequest()
                };
            }

            Console.WriteLine(
     $"File exists: {System.IO.File.Exists(result.FullPath)}");

            return PhysicalFile(
                result.FullPath!,
                result.ContentType!,
                enableRangeProcessing: true
            );
        }

        [HttpGet("GetJobs")]
        public IActionResult Test()
        {
            TranscodeJobDto[] t = [new(1,2,"inputPath", "outputPath"), new(2, 4, "inputPath", "outputPath"), new(3, 6, "inputPath", "outputPath")];
            return Ok(t);
        }
    }
    public class TranscodeJobDto
    {
        public TranscodeJobDto(int id, int movieId, string inputFilePath, string outputRoot)
        {
            Id = id;
            MovieId = movieId;
            InputFilePath = inputFilePath;
            OutputRoot = outputRoot;
        }

        public int Id { get; set; }
        public int MovieId { get; set; }

        public string InputFilePath { get; set; } = "";
        public string OutputRoot { get; set; } = "";


    }
}

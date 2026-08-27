using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Services;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeriesController : ControllerBase
    {
        [HttpGet("GetById/{id}")]
        public ActionResult GetById(int id)
        {
            SeriesDto seriesDto = new()
            {
                Id = 1,
                Title = "Test Title",
                Description = "asdasdasd",
                ImageUrl = "data:image/jpeg;base64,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",
                Release = DateOnly.FromDateTime(DateTime.Now),
                HighLightType = Models.Enums.HighlightType.NewSeason,
                Genres = ["action", "sci-fi", "adventure"],
                Seasons = [ new(){
                    Id = 1,
                    Title="SeasonOne",
                    Description="qwertzqwertzqwertzy",
                    SeasonNumber = 1,
                    Episodes = [
                        new(){
                            Id= 1,
                            Title="EpisodeOne",
                            EpisodeNumber=1,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 2,
                            Title="EpisodeTwo",
                            EpisodeNumber=2,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 3,
                            Title="EpisodeThree",
                            EpisodeNumber=3,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 4,
                            Title="EpisodeFour",
                            EpisodeNumber=4,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 5,
                            Title="EpisodeFive",
                            EpisodeNumber=5,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 6,
                            Title="EpisodeSix",
                            EpisodeNumber=6,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 7,
                            Title="EpisodeSeven",
                            EpisodeNumber=7,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 8,
                            Title="EpisodeEight",
                            EpisodeNumber=8,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 9,
                            Title="EpisodeNine",
                            EpisodeNumber=9,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 10,
                            Title="EpisodeTen",
                            EpisodeNumber=10,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 11,
                            Title="EpisodeEleven",
                            EpisodeNumber=11,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 12,
                            Title="EpisodeTwelve",
                            EpisodeNumber=12,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        ]

                },
                new(){
                    Id = 2,
                    Title="SeasonTwo",
                    Description="qwertzqwertzqwertzy",
                    SeasonNumber = 2,
                    Episodes = [
                        new(){
                            Id= 1,
                            Title="EpisodeOne",
                            EpisodeNumber=1,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 2,
                            Title="EpisodeTwo",
                            EpisodeNumber=2,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 3,
                            Title="EpisodeThree",
                            EpisodeNumber=3,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 4,
                            Title="EpisodeFour",
                            EpisodeNumber=4,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 5,
                            Title="EpisodeFive",
                            EpisodeNumber=5,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 6,
                            Title="EpisodeSix",
                            EpisodeNumber=6,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 7,
                            Title="EpisodeSeven",
                            EpisodeNumber=7,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 8,
                            Title="EpisodeEight",
                            EpisodeNumber=8,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 9,
                            Title="EpisodeNine",
                            EpisodeNumber=9,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 10,
                            Title="EpisodeTen",
                            EpisodeNumber=10,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 11,
                            Title="EpisodeEleven",
                            EpisodeNumber=11,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        new(){
                            Id= 12,
                            Title="EpisodeTwelve",
                            EpisodeNumber=12,
                            Description="Asdqwertzasdqwertz",
                            DurationInSecond = 1440,
                        },
                        ]

                }
                    ]
            };

            return Ok(seriesDto);
        }
    }
}

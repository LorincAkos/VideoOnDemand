using Domain.Enums;

namespace Application.DTOs.Movie
{
    public class MovieSearchDto
    {
        public HighlightType Highlight { get; set; }
        public List<string> Genres { get; set; } = [];
    }
}

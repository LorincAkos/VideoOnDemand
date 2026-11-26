using Application.DTOs.Page;

namespace Application.DTOs.Movie
{
    public class MovieSearchDto : PageRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public List<int> GenreIds { get; set; } = [];
    }
}

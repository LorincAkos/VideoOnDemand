using Application.DTOs.Page;

namespace Application.DTOs.Series
{
    public class SeriesSearchDto : PageRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public List<int> GenreIds { get; set; } = [];
    }
}

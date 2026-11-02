using Domain.Enums;

namespace Application.DTOs.Catalog
{
    public class CatalogDto
    {
        public int Id { get; set; }
        public TitleType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateOnly ReleaseDate { get; set; }
    }
}

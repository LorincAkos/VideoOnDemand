using VideoOnDemand.Models.DTOs;

namespace VideoOnDemand.Services.Interfaces
{
    public interface ICatalogService
    {
        List<CatalogDto> GetRange();
    }
}

using WebApplicationTest.Models;
using WebApplicationTest.Models.PaintingDTO;

namespace WebApplicationTest.Services.Interface
{
    public interface IPaintingsService
    {
        Task<IReadOnlyList<FeaturedPaintingDto>> GetFeaturedAsync(int count = 2, CancellationToken cancellationToken = default);
        Task<PaintingImageResult?> GetImageAsync(int id, CancellationToken cancellationToken = default);
        Task<Painting> CreateAsync(CreatePaintingRequest request, CancellationToken cancellationToken = default);
    }
}

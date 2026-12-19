using Microsoft.EntityFrameworkCore;
using WebApplicationTest.DataAccess;
using WebApplicationTest.Models;
using WebApplicationTest.Models.PaintingDTO;
using WebApplicationTest.Services.Interface;

namespace WebApplicationTest.Services
{
    public class PaintingsService(AppDbContext dbContext) : IPaintingsService
    {
        public async Task<IReadOnlyList<FeaturedPaintingDto>> GetFeaturedAsync(
            int count = 2,
            CancellationToken cancellationToken = default)
        {
            var safeCount = Math.Clamp(count, 1, 50);

            var rows = await dbContext.Paintings
                .AsNoTracking()
                .Where(p => p.IsDefaultFeatured)
                .OrderBy(p => p.Id)
                .Take(safeCount)
                .Select(p => new
                {
                    p.Id,
                    p.Title,
                    p.ArtistName,
                    p.Price,
                    p.ImageContentType,
                    p.ImageData
                })
                .ToListAsync(cancellationToken);

            return rows
                .Select(p => new FeaturedPaintingDto(
                    p.Id,
                    p.Title,
                    p.ArtistName,
                    p.Price,
                    $"data:{p.ImageContentType};base64,{Convert.ToBase64String(p.ImageData)}"
                ))
                .ToList();
        }

        public async Task<PaintingImageResult?> GetImageAsync(int id, CancellationToken cancellationToken = default)
        {
            var painting = await dbContext.Paintings
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new { p.ImageData, p.ImageContentType })
                .FirstOrDefaultAsync(cancellationToken);

            if (painting is null || painting.ImageData.Length == 0)
            {
                return null;
            }

            return new PaintingImageResult(painting.ImageData, painting.ImageContentType);
        }

        public async Task<Painting> CreateAsync(CreatePaintingRequest request, CancellationToken cancellationToken = default)
        {
            var painting = new Painting
            {
                Title = request.Title.Trim(),
                ArtistName = request.ArtistName.Trim(),
                Price = request.Price,
                ImageContentType = string.IsNullOrWhiteSpace(request.ImageContentType)
                    ? "image/png"
                    : request.ImageContentType.Trim(),
                ImageData = request.ImageData,
                IsDefaultFeatured = request.IsDefaultFeatured
            };

            dbContext.Paintings.Add(painting);
            await dbContext.SaveChangesAsync(cancellationToken);
            return painting;
        }
    }
}

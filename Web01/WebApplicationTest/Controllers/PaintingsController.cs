using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationTest.DataAccess;

namespace WebApplicationTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaintingsController(AppDbContext dbContext) : ControllerBase
    {
        [HttpGet("featured")]
        [AllowAnonymous]
        public async Task<IActionResult> GetFeaturedPaintings(CancellationToken cancellationToken)
        {
            var paintings = await dbContext.Paintings
                .Where(p => p.IsDefaultFeatured)
                .OrderBy(p => p.Id)
                .Take(2)
                .Select(p => new
                {
                    p.Id,
                    p.Title,
                    p.ArtistName,
                    p.Price,
                    imageUrl = $"data:{p.ImageContentType};base64,{Convert.ToBase64String(p.ImageData)}"
                })
                .ToListAsync(cancellationToken);

            return Ok(paintings);
        }

        [HttpGet("{id:int}/image")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPaintingImage(int id, CancellationToken cancellationToken)
        {
            var painting = await dbContext.Paintings
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (painting is null || painting.ImageData.Length == 0)
            {
                return NotFound();
            }

            return File(painting.ImageData, painting.ImageContentType);
        }
    }
}

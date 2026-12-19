namespace WebApplicationTest.Models.PaintingDTO
{
    public record CreatePaintingRequest
    (
    string Title,
    string ArtistName,
    decimal Price,
    string ImageContentType,
    byte[] ImageData,
    bool IsDefaultFeatured = false
    );
}

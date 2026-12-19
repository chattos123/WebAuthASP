namespace WebApplicationTest.Models.PaintingDTO
{
    public record FeaturedPaintingDto(
    int Id,
    string Title,
    string ArtistName,
    decimal Price,
    string ImageUrl
    );
}

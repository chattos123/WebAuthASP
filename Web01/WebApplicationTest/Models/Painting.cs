namespace WebApplicationTest.Models;

public class Painting
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ArtistName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageContentType { get; set; } = "image/png";
    public byte[] ImageData { get; set; } = [];
    public bool IsDefaultFeatured { get; set; }
}
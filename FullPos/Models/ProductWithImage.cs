namespace FullPos.Models
{
    public class ProductWithImage
    {
        public Product Product { get; set; } = new();
        public Stream? ImageStream { get; set; }
        public string? FileName { get; set; }
    }

}

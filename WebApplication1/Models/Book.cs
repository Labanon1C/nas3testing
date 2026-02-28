namespace WebApplication1.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; }
        public DateTime CreatedOnutc { get; set; }
        public DateTime UpdatedOnUtc { get; set; }
    }
}

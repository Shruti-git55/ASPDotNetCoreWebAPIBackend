namespace ASPDotNetCoreWebAPI.DTOs
{
    public class ItemDto
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;

    }
}

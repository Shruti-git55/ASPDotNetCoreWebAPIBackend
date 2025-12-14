namespace ASPDotNetCoreWebAPI.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;


        public ICollection<ItemLabel> ItemLabels { get; set; }
    }
}

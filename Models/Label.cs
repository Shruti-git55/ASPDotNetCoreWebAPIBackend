namespace ASPDotNetCoreWebAPI.Models
{
    public class Label
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
        public string Description { get; set; }

        public ICollection<ItemLabel> ItemLabels { get; set; }
    }
}

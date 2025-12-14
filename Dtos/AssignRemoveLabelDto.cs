namespace ASPDotNetCoreWebAPI.DTOs
{
    public class AssignRemoveLabelDto
    {
        public int LabelId { get; set; }
        public List<int> ItemIds { get; set; } = new();
    }
    
}
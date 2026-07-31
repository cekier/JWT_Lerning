namespace JWT_lern.Models
{
    public class Note
    {
        public Guid id { get; set; }
        public string title { get; set; }
        public string content { get; set; }
        public string ?UserId { get; set; }
    }
}

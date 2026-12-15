namespace DosyaPortali.Models
{
    public class ActivityLog
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime Created { get; set; }
    }
}

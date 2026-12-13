namespace DosyaPortali.Models
{
    public class UserFile
    {
        public int Id { get; set; }

        public int FileItemId { get; set; }
        public FileItem FileItem { get; set; } = null!;

        public int AppUserId { get; set; }
        public AppUser AppUser { get; set; } = null!;
    }
}

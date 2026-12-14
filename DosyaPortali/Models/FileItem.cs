using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.Models
{
    public class FileItem : BaseEntity
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string StoredFileName { get; set; } = string.Empty;

        public string OriginalName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long SizeBytes { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int AppUserId { get; set; }
        public AppUser AppUser { get; set; } = null!;

        public bool IsPublic { get; set; }

        public int DownloadCount { get; set; }

        public string? ShareToken { get; set; }

        public DateTime? ShareExpires { get; set; }
    }
}
namespace DosyaPortali.Models
{
    public class SiteSetting
    {
        public int Id { get; set; }
        public int StorageLimitMb { get; set; }
        public int MaxFileSizeMb { get; set; }
        public string BlockedExtensions { get; set; } = string.Empty;

        public long StorageLimitBytes => StorageLimitMb * 1024L * 1024L;
        public long MaxFileBytes => MaxFileSizeMb * 1024L * 1024L;

        public bool IsBlocked(string extension)
        {
            var list = BlockedExtensions.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return list.Contains(extension.ToLower());
        }
    }
}

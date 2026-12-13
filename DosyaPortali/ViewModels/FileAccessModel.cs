namespace DosyaPortali.ViewModels
{
    public class FileAccessModel
    {
        public int FileId { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<UserModel> Users { get; set; } = new();
        public List<int> SelectedUserIds { get; set; } = new();
    }
}

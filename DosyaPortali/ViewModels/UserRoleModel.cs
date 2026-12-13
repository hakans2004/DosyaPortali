namespace DosyaPortali.ViewModels
{
    public class UserRoleModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public List<string> AllRoles { get; set; } = new();
        public List<string> SelectedRoles { get; set; } = new();
    }
}

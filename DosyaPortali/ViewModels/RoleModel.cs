using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class RoleModel
    {
        public int Id { get; set; }

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol adı giriniz!")]
        public string Name { get; set; } = string.Empty;
    }
}

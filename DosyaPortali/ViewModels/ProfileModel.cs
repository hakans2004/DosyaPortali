using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class ProfileModel
    {
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad soyad giriniz!")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        public string? Email { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class UserModel
    {
        public int Id { get; set; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad soyad giriniz!")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Rol")]
        [Required(ErrorMessage = "Rol seçiniz!")]
        public string Role { get; set; } = string.Empty;
    }
}
using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class PasswordModel
    {
        [Display(Name = "Mevcut Parola")]
        [Required(ErrorMessage = "Mevcut parolayı giriniz!")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Display(Name = "Yeni Parola")]
        [Required(ErrorMessage = "Yeni parolayı giriniz!")]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır.")]
        public string NewPassword { get; set; } = string.Empty;

        [Display(Name = "Yeni Parola Tekrar")]
        [Compare("NewPassword", ErrorMessage = "Parolalar aynı değil.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}

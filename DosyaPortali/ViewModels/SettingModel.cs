using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class SettingModel
    {
        [Display(Name = "Kullanıcı Başına Depolama Sınırı (MB)")]
        [Range(10, 10000, ErrorMessage = "Depolama sınırı 10 ile 10000 MB arasında olmalıdır.")]
        public int StorageLimitMb { get; set; }

        [Display(Name = "En Büyük Dosya Boyutu (MB)")]
        [Range(1, 25, ErrorMessage = "Dosya boyutu 1 ile 25 MB arasında olmalıdır.")]
        public int MaxFileSizeMb { get; set; }

        [Display(Name = "Yasaklı Dosya Uzantıları")]
        [Required(ErrorMessage = "En az bir uzantı giriniz!")]
        public string BlockedExtensions { get; set; } = string.Empty;
    }
}

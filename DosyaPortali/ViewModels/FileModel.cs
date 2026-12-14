using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class FileModel : BaseModel
    {
        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık giriniz!")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Kategori")]
        [Required(ErrorMessage = "Kategori seçiniz!")]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public string? UploadedBy { get; set; }

        public string? OriginalName { get; set; }

        public long SizeBytes { get; set; }

        public bool IsOwner { get; set; }

        public int DownloadCount { get; set; }

        [Display(Name = "Görünürlük")]
        public bool IsPublic { get; set; }

        [Display(Name = "Dosya")]
        public IFormFile? UploadFile { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class CategoryModel : BaseModel
    {
        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori adı giriniz!")]
        public string Name { get; set; } = string.Empty;
    }
}
using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.Models
{
    public class Category : BaseEntity
    {
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}
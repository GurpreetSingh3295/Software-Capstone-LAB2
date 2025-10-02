using System.ComponentModel.DataAnnotations;

namespace SSD_Lab1.Models
{
    public class Company
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Years in Business")]
        [Range(0, 200)]
        public int YearsInBusiness { get; set; }

        [Required, Url]
        public string Website { get; set; } = string.Empty;

        public string? Province { get; set; }
    }
}

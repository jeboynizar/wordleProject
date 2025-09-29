using System.ComponentModel.DataAnnotations;

namespace wordleProject.Models
{
    public class Wordlemodel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Letters { get; set; } = string.Empty;

        public int Length { get; set; }

        public DateTime Created { get; set; } = DateTime.UtcNow;
        public int TimesGuessed { get; set; } = 0;

    }
}

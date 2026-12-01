using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class Election:CommonModel
    {
        [Key]
        public int ElectionID { get; set; }
        [ForeignKey("Country")]
        public int CountryID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? UrduTitle { get; set; }
        public DateTime ElectionDate { get; set; }
        public bool IsCurrent { get; set; } = true;

        public Country? Country { get; set; }
        public ICollection<ElectionTemplate> ElectionTemplates { get; set; } = new List<ElectionTemplate>();
    }
}

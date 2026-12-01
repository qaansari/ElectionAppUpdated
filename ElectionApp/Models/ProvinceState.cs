using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class ProvinceState : CommonModel
    {
        [Key]
        public int ProvinceStateID { get; set; }
        [ForeignKey("Country")]
        public int CountryID { get; set; }
        public Country Country { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? UrduName { get; set; }
        public string? ShortCode { get; set; }
        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}

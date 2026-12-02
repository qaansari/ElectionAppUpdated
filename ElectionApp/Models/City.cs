using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class City : CommonModel
    {
        [Key]
        public int CityID { get; set; }
        [ForeignKey("Country")]
        public int CountryID { get; set; }
        public Country Country { get; set; }
        [ForeignKey("ProvinceState")]
        public int? ProvinceStateID { get; set; }
        public ProvinceState ProvinceState { get; set; }
        public string Name { get; set; }
        public string? UrduName { get; set; }
        public ICollection<Constituency> Constituencies { get; set; } = new List<Constituency>();
    }
}

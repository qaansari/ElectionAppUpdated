using System.ComponentModel.DataAnnotations;

namespace ElectionApp.Models
{
    public class Country : CommonModel
    {
        [Key]
        public int CountryID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? UrduName { get; set; }
        public string IsoCode { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public ICollection<City> Cities { get; set; }=new List<City>();
        public ICollection<ProvinceState> ProvinceStates { get; set; }=new List<ProvinceState>();
    }
}

using ElectionApp.Models;

namespace ElectionApp.ViewModels
{
    public class CityVM:CommonModel
    {
        public int CityID { get; set; }
        public int CountryID { get; set; }
        public string? CountryName { get; set; }
        public int? ProvinceStateID { get; set; }
        public string? ProvinceStateName { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? UrduName { get; set; }
    }
}


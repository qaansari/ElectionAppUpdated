using ElectionApp.Models;

namespace ElectionApp.ViewModels
{
    public class ProvinceStateVM:CommonModel
    {
        public int ProvinceStateID { get; set; }
        public int CountryID { get; set; }
        public string? CountryName { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? UrduName { get; set; }
        public string? ShortCode { get; set; }
    }
}

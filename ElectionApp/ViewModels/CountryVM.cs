using ElectionApp.Models;

namespace ElectionApp.ViewModels
{
    public class CountryVM : CommonModel
    {
        public int CountryID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? UrduName { get; set; }
        public string IsoCode { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}

using ElectionApp.Models;

namespace ElectionApp.ViewModels
{
 
        public class ElectionVM : CommonModel
        {
            public int ElectionID { get; set; }
            public int CountryID { get; set; }
            public string Title { get; set; } = string.Empty;
            public string? UrduTitle { get; set; }
            public DateTime ElectionDate { get; set; }
            public bool IsCurrent { get; set; } = true;
    }
}

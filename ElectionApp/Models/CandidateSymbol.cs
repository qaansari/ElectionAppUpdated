using System.ComponentModel.DataAnnotations;

namespace ElectionApp.Models
{
    public class CandidateSymbol : CommonModel
    {
        [Key]
        public int CandidateSymbolID { get; set; }
        public string EnglishName { get; set; }
        public string? UrduName { get; set; }
        public string? URL { get; set; }
    }
}

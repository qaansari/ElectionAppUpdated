using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class Party : CommonModel
    {
        [Key]
        public int PartyID { get; set; }
        public string Title { get; set; }
        public string ShortTitle { get; set; }
        public string UrduTitle { get; set; }
        public string ShortUrduTitle { get; set; }
        [NotMapped]
        public string? ImageBase64String { get; set; } = "";
        public string? ImageURL { get; set; }
        public ICollection<Candidate> Candidates { get; set; }
    }
}

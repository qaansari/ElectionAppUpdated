using System.ComponentModel.DataAnnotations;

namespace ElectionApp.Models
{
    public class Constituency : CommonModel
    {
        [Key]
        public int ConstituencyID { get; set; }
        public string Title { get; set; }
        public string UrduTitle { get; set; }
        public int ConstituencyNo { get; set; }
        public string FullConstituencyEnglishName
        {
            get
            {
                return ConstituencyNo + " " + Title;
            }
        }
        public string FullConstituencyUrduName
        {
            get
            {
                return ConstituencyNo + " " + UrduTitle;
            }
        }
        public ICollection<ElectionTemplate> ElectionTemplates { get; set; }
        public ICollection<CandidateConstituency> CandidateConstituencies { get; set; }

    }
}

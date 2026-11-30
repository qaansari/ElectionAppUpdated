using System.ComponentModel.DataAnnotations;

namespace ElectionApp.Models
{
    public class AssemblyType : CommonModel
    {
        [Key]
        public int AssemblyTypeID { get; set; }
        public string Title { get; set; }
        public string ShortTitle { get; set; }
        public string UrduTitle { get; set; }
        public string ShortUrduTitle { get; set; }
        public ICollection<ElectionTemplate> ElectionTemplates { get; set; }
        public ICollection<CandidateConstituency> CandidateConstituencies { get; set; }
    }
}

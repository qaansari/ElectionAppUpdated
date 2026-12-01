using ElectionApp.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class CandidateConstituency : CommonModel
    {
        [Key]
        public int CandidateConstituencyID { get; set; }
        [ForeignKey("AssemblyType")]
        public int AssemblyTypeID { get; set; }
        [ForeignKey("Constituency")]
        public int ConstituencyID { get; set; }
        public string CandidatesIDs { get; set; }
        [NotMapped]
        public List<int> MultipleCandidateIDs { get; set; }
        [NotMapped]
        public string CandidateEnglishNames { get; set; }
        [NotMapped]
        public string CandidateUrduNames { get; set; }
        [NotMapped]
        public string CandidatePartyEnglishName { get; set; }
        [NotMapped]
        public string CandidatePartyUrduName { get; set; }
        public AssemblyType AssemblyType { get; set; }
        public Constituency Constituency { get; set; }
        public ICollection<CandidateConstituencyItem> CandidateConstituencyItems { get; set; } = new List<CandidateConstituencyItem>();
        //Additional Fields For User Dashboard
        [NotMapped]
        public int ElectionTemplateID { get; set; } = 0;
        [NotMapped]
        public List<CandidateVM>? Candidates { get; set; } = new List<CandidateVM>();
    }
}

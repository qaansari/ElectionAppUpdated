using ElectionApp.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class ElectionTemplate : CommonModel
    {
        [Key]
        public int ElectionTemplateID { get; set; }
        [ForeignKey("AssemblyType")]
        public int AssemblyTypeID { get; set; }
        [ForeignKey("Constituency")]
        public int ConstituencyID { get; set; }
        [NotMapped]
        public List<int> MultipleCandidatesIDs { get; set; }//Multiple Candidates Ids To Be Fetched From Frontend
        public string CandidatesIDs { get; set; }//Multiple Candidates Ids Comma Separated Values
        public int TotalPopulation { get; set; }
        public int TotalNoOfVoters { get; set; }
        public int NoOfMaleVoters { get; set; }
        public int NoOfFemaleVoters { get; set; }
        public string MajorIssues { get; set; }
        public string LastElectionDetails { get; set; }
        public int TotalPollingStations { get; set; }
        public int ResultPollingStations { get; set; }
        public AssemblyType AssemblyType { get; set; }
        public Constituency Constituency { get; set; }
        public ICollection<ResultTemplate> ResultTemplates { get; set; }
        [NotMapped]
        public string CandidateEnglishNames { get; set; }
        [NotMapped]
        public string CandidateUrduNames { get; set; }
        [NotMapped]
        public string CandidatePartyEnglishName { get; set; }
        [NotMapped]
        public string CandidatePartyUrduName { get; set; }
        [NotMapped]
        public string? PartyNameCandidateNameEnglish { get; set; } = "";
        [NotMapped]
        public string? PartyNameCandidateNameUrdu { get; set; } = "";
        [NotMapped]
        public string? CandidateImages { get; set; } = "";
        [NotMapped]
        public List<CandidateVM>? Candidates { get; set; } = new List<CandidateVM>();

    }
}

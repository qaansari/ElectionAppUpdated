using ElectionApp.Models;
using System.ComponentModel.DataAnnotations;

namespace ElectionApp.ViewModels
{
    public class ElectionTemplateVM : CommonModel
    {
        [Key]
        public int ElectionTemplateID { get; set; }
        public int AssemblyTypeID { get; set; }
        public int ConstituencyID { get; set; }
        public List<int> MultipleCandidatesIDs { get; set; }//Multiple Candidates Ids To Be Fetched From Frontend
        public string? CandidatesIDs { get; set; }//Multiple Candidates Ids Comma Separated Values
        public int TotalPopulation { get; set; }
        public int TotalNoOfVoters { get; set; }
        public int NoOfMaleVoters { get; set; }
        public int NoOfFemaleVoters { get; set; }
        public string? MajorIssues { get; set; } = "";
        public string? LastElectionDetails { get; set; } = "";
        public int TotalPollingStations { get; set; }
        public int ResultPollingStations { get; set; }
        public AssemblyTypeVM? AssemblyType { get; set; }
        public ConstituencyVM? Constituency { get; set; }
        public List<ResultTemplateVM>? ResultTemplates { get; set; }
        public string? CandidateEnglishNames { get; set; } = "";
        public string? CandidateUrduNames { get; set; } = "";
        public string? CandidateImages { get; set; } = "";
        public string? CandidatePartyEnglishName { get; set; } = "";
        public string? CandidatePartyUrduName { get; set; } = "";
        public string? AssemblyTypeUrduName { get; set; } = "";
        public string? AssemblyTypeEnglishName { get; set; } = "";
        public string? AssemblyTypeShortEnglishName { get; set; } = "";
        public string? AssemblyTypeShortUrduName { get; set; } = "";
        public string? ConstituencyUrduName { get; set; } = "";
        public string? ConstituencyEnglishName { get; set; } = "";
        public string? FullConstituencyUrduName { get; set; } = "";
        public string? FullConstituencyEnglishName { get; set; } = "";
        public string? PartyNameCandidateNameEnglish { get; set; } = "";
        public string? PartyNameCandidateNameUrdu { get; set; } = "";
        public List<CandidateVM>? Candidates { get; set; } = new List<CandidateVM>();
    }
    public class ElectionTemplateVMListRsp
    {
        public List<ElectionTemplateVM> VMResponse { get; set; }
    }
    public class ElectionTemplateVMRsp
    {
        public ElectionTemplateVM VMResponse { get; set; }
    }
}

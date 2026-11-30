using ElectionApp.Models;

namespace ElectionApp.ViewModels
{
    public class CandidateVM : CommonModel
    {
        public int CandidateID { get; set; }
        public string Name { get; set; }
        public string UrduName { get; set; }
        public string Gender { get; set; }
        public int PartyID { get; set; }
        public int CandidateSymbolID { get; set; }
        public string? PartyEnglishName { get; set; }
        public string? PartyUrduName { get; set; }
        public string ImageBase64String { get; set; } = "";
        public string ImageURL { get; set; } = "";
        public int NoOfVotes { get; set; }
        public bool IsLeading { get; set; } = false;
        public bool IsRunnerUp { get; set; } = false;
        public bool IsWinner { get; set; } = false;
        public int TotalPollingStations { get; set; }
        public int ResultPollingStations { get; set; }
        public PartyVM? Party { get; set; }
        public CandidateSymbolVM? CandidateSymbol { get; set; }
        public List<ResultTemplateVM>? ResultTemplates { get; set; }
        public string ConstituencyFullNameWithAssemblyType { get; set; } = "";
        public string? PartyEnglish
        {
            get
            {
                if (this.Party != null)
                {
                    return this.Party.Title;
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        public string? PartyUrdu
        {
            get
            {
                if (this.Party != null)
                {
                    return this.Party.UrduTitle;
                }
                else
                {
                    return string.Empty;
                }
            }
        }
    }
    public class CandidateVMListRsp
    {
        public List<CandidateVM> VMResponse { get; set; }
    }
    public class CandidateVMRsp
    {
        public CandidateVM VMResponse { get; set; }
    }
}

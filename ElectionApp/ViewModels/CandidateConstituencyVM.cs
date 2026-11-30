using ElectionApp.Models;

namespace ElectionApp.ViewModels
{
    public class CandidateConstituencyVM : CommonModel
    {
        public int CandidateConstituencyID { get; set; }
        public int AssemblyTypeID { get; set; }
        public int ConstituencyID { get; set; }
        public string CandidatesIDs { get; set; } = "";
        public List<int> MultipleCandidateIDs { get; set; }
        public string? CandidateEnglishNames { get; set; } = "";
        public string? CandidateUrduNames { get; set; } = "";
        public string? CandidatePartyEnglishName { get; set; } = "";
        public string? CandidatePartyUrduName { get; set; } = "";
        public AssemblyTypeVM? AssemblyType { get; set; }
        public ConstituencyVM? Constituency { get; set; }
        public List<CandidateVM>? Candidates { get; set; } = new List<CandidateVM>();
        public string? ConstituencyTitle
        {
            get
            {
                if (this.Constituency != null)
                {
                    return this.Constituency.Title;
                }
                else
                {
                    return "";
                }
            }
        }
        public string? ConstituencyUrduTitle
        {
            get
            {
                if (this.Constituency != null)
                {
                    return this.Constituency.UrduTitle;
                }
                else
                {
                    return "";
                }
            }
        }
        public string? AssemblyTypeTitle
        {
            get
            {
                if (this.AssemblyType != null)
                {
                    return this.AssemblyType.Title;
                }
                else
                {
                    return "";
                }
            }
        }
        public string? AssemblyTypeUrduTitle
        {
            get
            {
                if (this.AssemblyType != null)
                {
                    return this.AssemblyType.UrduTitle;
                }
                else
                {
                    return "";
                }
            }
        }
    }
    public class CandidateConstituencyVMListRsp
    {
        public List<CandidateConstituencyVM> VMResponse { get; set; }
    }
    public class CandidateConstituencyVMRsp
    {
        public CandidateConstituencyVM VMResponse { get; set; }
    }
}

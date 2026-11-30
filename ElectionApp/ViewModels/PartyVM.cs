using ElectionApp.Models;

namespace ElectionApp.ViewModels
{
    public class PartyVM : CommonModel
    {
        public int PartyID { get; set; }
        public string Title { get; set; }
        public string ShortTitle { get; set; }
        public string UrduTitle { get; set; }
        public string ShortUrduTitle { get; set; }
        public string? ImageBase64String { get; set; } = "";
        public string? ImageURL { get; set; }
        public List<CandidateVM>? Candidates { get; set; }
    }
    public class PartyVMListRsp
    {
        public List<PartyVM> VMResponse { get; set; }
    }
    public class PartyVMRsp
    {
        public PartyVM VMResponse { get; set; }
    }
}

using ElectionApp.Models;

namespace ElectionApp.ViewModels
{
    public class CandidateSymbolVM : CommonModel
    {
        public int CandidateSymbolID { get; set; }
        public string EnglishName { get; set; }
        public string? UrduName { get; set; }
        public string? ImageBase64String { get; set; }
        public string? URL { get; set; }
    }
    public class CandidateSymbolVMRsp
    {
        public CandidateSymbolVM VMResponse { get; set; }
    }
    public class CandidateSymbolVMListRsp
    {
        public List<CandidateSymbolVM>? VMResponse { get; set; }
    }
}

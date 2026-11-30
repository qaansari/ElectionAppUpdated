using ElectionApp.Models;

namespace ElectionApp.ViewModels
{
    public class ResultTemplateVM : CommonModel
    {
        public int ResultTemplateID { get; set; }
        public int ElectionTemplateID { get; set; }
        public string CandidateName { get; set; }
        public int? CandidateID { get; set; }
        public int NoOfVotes { get; set; }
        public bool? IsLeading { get; set; }
        public bool? IsWinner { get; set; }
        public bool? IsRunnerUp { get; set; }

        public ElectionTemplateVM? ElectionTemplate { get; set; }
        public CandidateVM? Candidate { get; set; }
        public List<ResultTemplateHistoryVM>? ResultTemplateHistories { get; set; }
    }
    public class ResultTemplateVMReq
    {
        public List<ResultTemplateVM>? VMRequest { get; set; }
        public int TotalPollingStations { get; set; }
        public int ResultPollingStations { get; set; }
        public int WinningCandidateID { get; set; }
    }
    public class ResultTemplateVMRsp
    {
        public ResultTemplateVM VMResponse { get; set; }
    }
    public class ResultTemplateVMListRsp
    {
        public List<ResultTemplateVM>? VMResponse { get; set; }
    }
}

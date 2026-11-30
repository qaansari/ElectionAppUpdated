namespace ElectionApp.ViewModels
{
    public class DashbaordVM
    {
        public int TotalCandidates { get; set; }
        public int TotalConstituencies { get; set; }
    }
    public class DashboardVMRsp
    {
        public DashbaordVM VMResponse { get; set; }
    }
}

using ElectionApp.Models;

namespace ElectionApp.ViewModels
{
    public class AssemblyTypeVM : CommonModel
    {
        public int AssemblyTypeID { get; set; }
        public string Title { get; set; }
        public string ShortTitle { get; set; }
        public string UrduTitle { get; set; }
        public string ShortUrduTitle { get; set; }
        public List<ElectionTemplateVM>? ElectionTemplates { get; set; }
        public List<CandidateConstituencyVM>? CandidateConstituencies { get; set; }

    }
    public class AssemblyTypeVMListRsp
    {
        public List<AssemblyTypeVM> VMResponse { get; set; }
    }
    public class AssemblyTypeVMRsp
    {
        public AssemblyTypeVM VMResponse { get; set; }
    }
}

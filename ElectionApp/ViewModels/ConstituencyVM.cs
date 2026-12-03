
using ElectionApp.Models;

namespace ElectionApp.ViewModels
{
    public class ConstituencyVM : CommonModel
    {
        public int ConstituencyID { get; set; }
        public string Title { get; set; }
        public string UrduTitle { get; set; }
        public int ConstituencyNo { get; set; }
        public string FullConstituencyEnglishName
        {
            get
            {
                return ConstituencyNo + " " + Title;
            }
        }
        public string FullConstituencyUrduName
        {
            get
            {
                return ConstituencyNo + " " + UrduTitle;
            }
        }
        public int? CityID { get; set; }
        public string? CityName { get; set; }
        public int? ProvinceStateID { get; set; }
        public string? ProvinceStateName { get; set; }
        public int? CountryID { get; set; }
        public string? CountryName { get; set; }
        public List<ElectionTemplateVM>? ElectionTemplates { get; set; }
        public List<CandidateConstituencyVM>? CandidateConstituencies { get; set; }
    }
    public class ConstituencyVMListRsp
    {
        public List<ConstituencyVM> VMResponse { get; set; }
    }
    public class ConstituencyVMRsp
    {
        public ConstituencyVM VMResponse { get; set; }
    }
}

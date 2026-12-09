namespace ElectionApp.ViewModels
{
    public class DashboardConstituencyVM
    {
        public int CandidateConstituencyID { get; set; }
        public int AssemblyTypeID { get; set; }
        public int ConstituencyID { get; set; }
        public string CandidatesIDs { get; set; } = "";
        public string? CandidateEnglishNames { get; set; } = "";
        public string? CandidateUrduNames { get; set; } = "";
        public string? CandidatePartyEnglishName { get; set; } = "";
        public string? CandidatePartyUrduName { get; set; } = "";
        public AssemblyTypeVM? AssemblyType { get; set; }
        public ConstituencyVM? Constituency { get; set; }
        //Additional Fields For User Dashboard
        public int ElectionTemplateID { get; set; } = 0;
        public List<CandidateVM>? Candidates { get; set; }
        public string CandidatesConstituenciesFullName
        {
            get
            {
                if (this.Constituency != null && this.AssemblyType != null)
                {
                    return this.Constituency.Title + " " + this.AssemblyType.ShortTitle + " " + this.Constituency.ConstituencyNo;
                }
                else
                {
                    return "";
                }
            }
        }
        public string CandidatesConstituenciesNameWithAssemblyType
        {
            get
            {
                if (this.Constituency != null && this.AssemblyType != null)
                {
                    return this.AssemblyType.ShortTitle + " " + this.Constituency.ConstituencyNo;
                }
                else
                {
                    return "";
                }
            }
        }
        public int TotalPollingStations { get; set; }
        public int ResultPollingStations { get; set; }
        public int PollingProgressPercent => TotalPollingStations > 0
    ? (int)Math.Round((double)ResultPollingStations * 100 / TotalPollingStations)
    : 0;
    }
    public class DashboardConstituencyVMListRsp
    {
        public List<DashboardConstituencyVM> VMResponse { get; set; }
    }
}

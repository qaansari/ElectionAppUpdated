namespace ElectionApp.ViewModels
{
    public class DashboardFilterRequest
    {
        public string? SearchText { get; set; }
        public int? CountryID { get; set; }
        public int? ProvinceStateID { get; set; }
        public int? CityID { get; set; }
        public int? AssemblyTypeID { get; set; }
        public int? PartyID { get; set; }
        public int? ElectionID { get; set; }
        /// <summary>
        /// "All", "WinnerDeclared", "Leading", "Pending"
        /// </summary>
        public string ResultStatus { get; set; } = "All";
    }
}
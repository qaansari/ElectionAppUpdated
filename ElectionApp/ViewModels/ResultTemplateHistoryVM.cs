namespace ElectionApp.ViewModels
{
    public class ResultTemplateHistoryVM
    {
        public int ResultTemplateHistoryID { get; set; }
        public int ResultTemplateID { get; set; }
        public string Description { get; set; }
        public ResultTemplateVM? ResultTemplate { get; set; }
    }
}

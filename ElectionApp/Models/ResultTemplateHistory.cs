using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class ResultTemplateHistory : CommonModel
    {
        [Key]
        public int ResultTemplateHistoryID { get; set; }
        [ForeignKey("ResultTemplate")]
        public int ResultTemplateID { get; set; }
        public string Description { get; set; }
        public ResultTemplate ResultTemplate { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class Candidate : CommonModel
    {
        [Key]
        public int CandidateID { get; set; }
        public string Name { get; set; }
        public string UrduName { get; set; }
        public string Gender { get; set; }
        [ForeignKey("Party")]
        public int PartyID { get; set; }
        [ForeignKey("CandidateSymbol")]
        public int CandidateSymbolID { get; set; }
        [NotMapped]
        public string ImageBase64String { get; set; } = "";
        public string ImageURL { get; set; }
        public Party Party { get; set; }
        public CandidateSymbol CandidateSymbol { get; set; }
        public ICollection<ResultTemplate> ResultTemplates { get; set; }
        public ICollection<CandidateConstituencyItem> CandidateConstituencyItems { get; set; } = new List<CandidateConstituencyItem>();
        public ICollection<ElectionTemplateCandidate> ElectionTemplateCandidates { get; set; } = new List<ElectionTemplateCandidate>();
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class CandidateConstituencyItem
    {
        [Key]
        public int CandidateConstituencyItemID { get; set; }
        [ForeignKey("CandidateConstituency")]
        public int CandidateConstituencyID { get; set; }
        [ForeignKey("Candidate")]
        public int CandidateID { get; set; }
        public CandidateConstituency? CandidateConstituency { get; set; }
        public Candidate? Candidate { get; set; }
    }
}

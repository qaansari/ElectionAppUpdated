using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class ResultTemplate : CommonModel
    {
        [Key]
        public int ResultTemplateID { get; set; }
        [ForeignKey("ElectionTemplate")]
        public int ElectionTemplateID { get; set; }
        [ForeignKey("Candidate")]
        public int CandidateID { get; set; }
        public int NoOfVotes { get; set; }
        public bool IsLeading { get; set; }
        public bool IsWinner { get; set; }
        public bool IsRunnerUp { get; set; }

        public ElectionTemplate ElectionTemplate { get; set; }
        public Candidate Candidate { get; set; }
        public ICollection<ResultTemplateHistory> ResultTemplateHistories { get; set; }
    }
}

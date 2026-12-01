using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class ElectionTemplateCandidate
    {
        [Key]
        public int ElectionTemplateCandidateID { get; set; }
        [ForeignKey("ElectionTemplate")]
        public int ElectionTemplateID { get; set; }
        [ForeignKey("Candidate")]
        public int CandidateID { get; set; }
        public ElectionTemplate? ElectionTemplate { get; set; }
        public Candidate? Candidate { get; set; }
    }
}

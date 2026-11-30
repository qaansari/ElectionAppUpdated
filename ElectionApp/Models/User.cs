using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectionApp.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }
        [DataType(DataType.EmailAddress)]
        public string EmailAddress { get; set; }
        public string Password { get; set; }
        [ForeignKey("Role")]
        public int RoleID { get; set; }
        public Role Role { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public DateTime? DeletedDateTime { get; set; }
        public bool IsDeleted { get; set; } = false;
        [InverseProperty("CreatedByUser")]
        public ICollection<Party> PartiesCreated { get; set; }
        [InverseProperty("UpdatedByUser")]
        public ICollection<Party> PartiesUpdated { get; set; }
        [InverseProperty("DeletedByUser")]
        public ICollection<Party> PartiesDeleted { get; set; }
        [InverseProperty("CreatedByUser")]
        public ICollection<Candidate> CandidatesCreated { get; set; }
        [InverseProperty("UpdatedByUser")]
        public ICollection<Candidate> CandidatesUpdated { get; set; }
        [InverseProperty("DeletedByUser")]
        public ICollection<Candidate> CandidatesDeleted { get; set; }
        [InverseProperty("CreatedByUser")]
        public ICollection<AssemblyType> AssemblyTypesCreated { get; set; }
        [InverseProperty("UpdatedByUser")]
        public ICollection<AssemblyType> AssemblyTypesUpdated { get; set; }
        [InverseProperty("DeletedByUser")]
        public ICollection<AssemblyType> AssemblyTypesDeleted { get; set; }
        [InverseProperty("CreatedByUser")]
        public ICollection<Constituency> ConstituenciesCreated { get; set; }
        [InverseProperty("UpdatedByUser")]
        public ICollection<Constituency> ConstituenciesUpdated { get; set; }
        [InverseProperty("DeletedByUser")]
        public ICollection<Constituency> ConstituenciesDeleted { get; set; }
        [InverseProperty("CreatedByUser")]
        public ICollection<ElectionTemplate> ElectionTemplatesCreated { get; set; }
        [InverseProperty("UpdatedByUser")]
        public ICollection<ElectionTemplate> ElectionTemplatesUpdated { get; set; }
        [InverseProperty("DeletedByUser")]
        public ICollection<ElectionTemplate> ElectionTemplatesDeleted { get; set; }
        [InverseProperty("CreatedByUser")]
        public ICollection<CandidateConstituency> CandidateConstituenciesCreated { get; set; }
        [InverseProperty("UpdatedByUser")]
        public ICollection<CandidateConstituency> CandidateConstituenciesUpdated { get; set; }
        [InverseProperty("DeletedByUser")]
        public ICollection<CandidateConstituency> CandidateConstituenciesDeleted { get; set; }
        [InverseProperty("CreatedByUser")]
        public ICollection<ResultTemplate> ResultTemplatesCreated { get; set; }
        [InverseProperty("UpdatedByUser")]
        public ICollection<ResultTemplate> ResultTemplatesUpdated { get; set; }
        [InverseProperty("DeletedByUser")]
        public ICollection<ResultTemplate> ResultTemplatesDeleted { get; set; }
        [InverseProperty("CreatedByUser")]
        public ICollection<ResultTemplateHistory> ResultTemplateHistoriesCreated { get; set; }
        [InverseProperty("UpdatedByUser")]
        public ICollection<ResultTemplateHistory> ResultTemplateHistoriesUpdated { get; set; }
        [InverseProperty("DeletedByUser")]
        public ICollection<ResultTemplateHistory> ResultTemplateHistoriesDeleted { get; set; }
        [InverseProperty("CreatedByUser")]
        public ICollection<CandidateSymbol> CandidateSymbolsCreated { get; set; }
        [InverseProperty("UpdatedByUser")]
        public ICollection<CandidateSymbol> CandidateSymbolsUpdated { get; set; }
        [InverseProperty("DeletedByUser")]
        public ICollection<CandidateSymbol> CandidateSymbolsDeleted { get; set; }
    }
}

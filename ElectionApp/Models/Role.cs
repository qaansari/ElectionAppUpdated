using System.ComponentModel.DataAnnotations;

namespace ElectionApp.Models
{
    public class Role
    {
        [Key]
        public int RoleID { get; set; }
        public string Title { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public DateTime? DeletedDateTime { get; set; }
        public bool IsDeleted { get; set; } = false;
        public ICollection<User> Users { get; set; }
    }
}

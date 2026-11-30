namespace ElectionApp.ViewModels
{
    public class UserVM
    {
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
        public string EmailAddress { get; set; }
        public string Password { get; set; }
        public int RoleID { get; set; }
        public RoleVM? Role { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public DateTime? DeletedDateTime { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
    public class UserVMListRsp
    {
        public List<UserVM> VMResponse { get; set; }
    }
    public class UserVMRsp
    {
        public UserVM VMResponse { get; set; }
    }
}

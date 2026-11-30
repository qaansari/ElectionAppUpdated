namespace ElectionApp.ViewModels
{
    public class LoginVM
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class LoginVMRsp
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public int RoleID { get; set; }
        public string RoleTitle { get; set; }
        public string AuthToken { get; set; }
    }
}

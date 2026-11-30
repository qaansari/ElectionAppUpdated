namespace ElectionApp.ViewModels
{
    public class RoleVM
    {
        public int RoleID { get; set; }
        public string Title { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public DateTime? DeletedDateTime { get; set; }
        public bool IsDeleted { get; set; } = false;
        public List<UserVM>? Users { get; set; }
    }
    public class RoleVMListRsp
    {
        public List<RoleVM> VMResponse { get; set; }
    }
    public class RoleVMRsp
    {
        public RoleVM VMResponse { get; set; }
    }
}

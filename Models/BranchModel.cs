namespace GymManagementSystem.Models
{
    public class BranchModel
    {
        public int BranchID { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public int? SystemUserID { get; set; }
        public string? FullName { get; set; } // Manager's Full Name
        public string? ManagerContactNo { get; set; } // Manager's Contact Number
        public string? ManagerEmail { get; set; } // Manager's Email
        public string? UserName { get; set; } // Username for branch access
        public string? Password { get; set; } // Password for branch access
    }
}

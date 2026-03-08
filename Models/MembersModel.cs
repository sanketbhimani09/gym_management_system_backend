
namespace GymManagementSystem.Models
{
    public class MembersModel
    {
        public int MemberID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string EmergencyContactNo { get; set; }
        public string EmergencyContactName { get; set; }
        public double Weight { get; set; }
        public double Height { get; set; }
        public string Address { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int BranchID { get; set; }

        // Additional properties for joined data

        public string? BranchName { get; set; } // Nullable
        public int? MembershipPlanID { get; set; } // Nullable
        public int? DurationOfMonths { get; set; } // Nullable
        public decimal? Price { get; set; } // Nullable
    }
}

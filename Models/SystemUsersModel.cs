namespace GymManagementSystem.Models
{
    public class SystemUsersModel
    {
        public int SystemUserId { get; set; }
        public string FullName { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // Admin or Manager
    }
}

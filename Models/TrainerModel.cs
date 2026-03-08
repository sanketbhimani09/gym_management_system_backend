namespace GymManagementSystem.Models
{
    public class TrainerModel
    {
        public int TrainerID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public int Experience { get; set; }
        public int BranchID { get; set; }
        public string ImagePath { get; set; }
        public int ClassID { get; set; }
        public string? ClassName {  get; set; } 
    }
}

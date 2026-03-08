namespace GymManagementSystem.Models
{
    public class MembershipPlanModel
    {
        public int MembershipPlanID { get; set; }
        public int DurationOfMonths { get; set; }
        public decimal Price { get; set; }
        public bool IncludePersonalTrainer { get; set; }
        public bool IncludeUlimitedEquipment { get; set; }
        public bool IncludeDrinks { get; set; }
    }
}

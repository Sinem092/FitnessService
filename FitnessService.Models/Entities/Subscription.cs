namespace FitnessService.Models.Entities
{
    public class Subscription
    {
        public int Id { get; set; }
        public Client Client { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string PlanType { get; set; }
        public bool IsActive { get; set; }
    }
}

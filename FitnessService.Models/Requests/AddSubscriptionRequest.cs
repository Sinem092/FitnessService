namespace FitnessService.Models.Requests
{
    public class AddSubscriptionRequest
    {
        public int ClientId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string PlanType { get; set; }
    }
}

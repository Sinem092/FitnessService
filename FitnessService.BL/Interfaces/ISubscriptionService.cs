using FitnessService.Models.Entities;

namespace FitnessService.BL.Interfaces
{
    public interface ISubscriptionService
    {
        void AddSubscription(Subscription subscription);
        Subscription? GetSubscriptionById(int id);
        List<Subscription> GetAllSubscriptions();
        void UpdateSubscription(Subscription subscription);
        void DeleteSubscription(int id);
        List<Subscription> GetSubscriptionsByClientId(int clientId);
        Subscription? CreateSubscription(int clientId, DateTime startDate, DateTime endDate, string planType);
        void DeactivateSubscription(int subscriptionId);
    }
}

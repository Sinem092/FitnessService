using FitnessService.Models.Entities;

namespace FitnessService.DL.Interfaces
{
    public interface ISubscriptionRepository
    {
        void AddSubscription(Subscription subscription);
        Subscription? GetSubscriptionById(int id);
        List<Subscription> GetAllSubscriptions();
        void UpdateSubscription(Subscription subscription);
        void DeleteSubscription(int id);
        List<Subscription> GetSubscriptionsByClientId(int clientId);
    }
}

using System.Collections.Concurrent;
using FitnessService.DL.Interfaces;
using FitnessService.Models.Entities;

namespace FitnessService.DL.Repositories
{
    public class InMemorySubscriptionRepository : ISubscriptionRepository
    {
        private static readonly ConcurrentDictionary<int, Subscription> Store = new();
        private static int _nextId = 1;

        public void AddSubscription(Subscription subscription)
        {
            if (subscription == null) return;
            if (subscription.Id == 0)
            {
                subscription.Id = Interlocked.Increment(ref _nextId);
            }
            Store[subscription.Id] = new Subscription
            {
                Id = subscription.Id,
                Client = subscription.Client,
                StartDate = subscription.StartDate,
                EndDate = subscription.EndDate,
                PlanType = subscription.PlanType,
                IsActive = subscription.IsActive
            };
        }

        public Subscription? GetSubscriptionById(int id) =>
            Store.TryGetValue(id, out var s) ? s : null;

        public List<Subscription> GetAllSubscriptions() =>
            Store.Values.OrderBy(s => s.Id).ToList();

        public void UpdateSubscription(Subscription subscription)
        {
            if (Store.ContainsKey(subscription.Id))
            {
                Store[subscription.Id] = subscription;
            }
        }

        public void DeleteSubscription(int id) => Store.TryRemove(id, out _);

        public List<Subscription> GetSubscriptionsByClientId(int clientId) =>
            Store.Values.Where(s => s.Client?.Id == clientId).ToList();
    }
}

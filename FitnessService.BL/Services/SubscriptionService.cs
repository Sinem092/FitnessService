using FitnessService.BL.Interfaces;
using FitnessService.DL.Interfaces;
using FitnessService.Models.Entities;

namespace FitnessService.BL.Services
{
    internal class SubscriptionService : ISubscriptionService
    {
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IClientRepository _clientRepository;

        public SubscriptionService(
            ISubscriptionRepository subscriptionRepository,
            IClientRepository clientRepository)
        {
            _subscriptionRepository = subscriptionRepository;
            _clientRepository = clientRepository;
        }

        public void AddSubscription(Subscription subscription)
        {
            if (subscription == null) return;

            if (subscription.Id == 0)
            {
                var allSubscriptions = _subscriptionRepository.GetAllSubscriptions();
                subscription.Id = allSubscriptions.Count > 0 ? allSubscriptions.Max(s => s.Id) + 1 : 1;
            }

            _subscriptionRepository.AddSubscription(subscription);
        }

        public Subscription? GetSubscriptionById(int id)
        {
            return _subscriptionRepository.GetSubscriptionById(id);
        }

        public List<Subscription> GetAllSubscriptions()
        {
            return _subscriptionRepository.GetAllSubscriptions();
        }

        public void UpdateSubscription(Subscription subscription)
        {
            _subscriptionRepository.UpdateSubscription(subscription);
        }

        public void DeleteSubscription(int id)
        {
            _subscriptionRepository.DeleteSubscription(id);
        }

        public List<Subscription> GetSubscriptionsByClientId(int clientId)
        {
            return _subscriptionRepository.GetSubscriptionsByClientId(clientId);
        }

        public Subscription? CreateSubscription(int clientId, DateTime startDate, DateTime endDate, string planType)
        {
            var client = _clientRepository.GetById(clientId);
            if (client == null)
            {
                return null;
            }

            var subscription = new Subscription
            {
                Client = client,
                StartDate = startDate,
                EndDate = endDate,
                PlanType = planType,
                IsActive = true
            };

            var allSubscriptions = _subscriptionRepository.GetAllSubscriptions();
            subscription.Id = allSubscriptions.Count > 0 ? allSubscriptions.Max(s => s.Id) + 1 : 1;

            _subscriptionRepository.AddSubscription(subscription);
            return subscription;
        }

        public void DeactivateSubscription(int subscriptionId)
        {
            var subscription = _subscriptionRepository.GetSubscriptionById(subscriptionId);
            if (subscription == null || !subscription.IsActive)
            {
                return;
            }

            subscription.IsActive = false;
            _subscriptionRepository.UpdateSubscription(subscription);
        }
    }
}

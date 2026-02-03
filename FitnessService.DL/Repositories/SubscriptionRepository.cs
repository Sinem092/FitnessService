using System;
using System.Collections.Generic;
using System.Linq;
using FitnessService.DL.Interfaces;
using FitnessService.Models.Configurations;
using FitnessService.Models.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace FitnessService.DL.Repositories
{
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly IOptionsMonitor<MongoDbConfiguration> _mongoDbConfiguration;
        private readonly ILogger<SubscriptionRepository> _logger;
        private readonly IMongoCollection<Subscription> _subscriptionsCollection;

        public SubscriptionRepository(IOptionsMonitor<MongoDbConfiguration> mongoDbConfiguration,
            ILogger<SubscriptionRepository> logger,
            IMongoClient mongoClient)
        {
            _mongoDbConfiguration = mongoDbConfiguration;
            _logger = logger;
            var database = mongoClient.GetDatabase(_mongoDbConfiguration.CurrentValue.DatabaseName);
            _subscriptionsCollection = database.GetCollection<Subscription>($"{nameof(Subscription)}s");
        }

        public void AddSubscription(Subscription subscription)
        {
            if (subscription == null) return;
            try
            {
                _subscriptionsCollection.InsertOne(subscription);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding subscription");
                throw;
            }
        }

        public void DeleteSubscription(int id)
        {
            if (id <= 0) return;
            try
            {
                _subscriptionsCollection.DeleteOne(s => s.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting subscription");
                throw;
            }
        }

        public List<Subscription> GetAllSubscriptions()
        {
            try
            {
                return _subscriptionsCollection.Find(_ => true).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all subscriptions");
                throw;
            }
        }

        public Subscription? GetSubscriptionById(int id)
        {
            if (id <= 0) return null;
            try
            {
                return _subscriptionsCollection.Find(s => s.Id == id).FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving subscription by id");
                throw;
            }
        }

        public List<Subscription> GetSubscriptionsByClientId(int clientId)
        {
            if (clientId <= 0) return new List<Subscription>();
            try
            {
                return _subscriptionsCollection.Find(s => s.Client.Id == clientId).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting subscriptions by client id");
                throw;
            }
        }

        public void UpdateSubscription(Subscription subscription)
        {
            try
            {
                _subscriptionsCollection.ReplaceOne(s => s.Id == subscription.Id, subscription);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating subscription");
                throw;
            }
        }
    }
}

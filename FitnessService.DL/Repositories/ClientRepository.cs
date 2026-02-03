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
    public class ClientRepository : IClientRepository
    {
        private readonly IMongoCollection<Client> _clientsCollection;
        private readonly IOptionsMonitor<MongoDbConfiguration> _mongoDbConfiguration;
        private readonly ILogger<ClientRepository> _logger;

        public ClientRepository(
            IOptionsMonitor<MongoDbConfiguration> mongoDbConfiguration,
            IMongoClient mongoClient,
            ILogger<ClientRepository> logger)
        {
            _mongoDbConfiguration = mongoDbConfiguration;
            _logger = logger;
            var database = mongoClient.GetDatabase(_mongoDbConfiguration.CurrentValue.DatabaseName);
            _clientsCollection = database.GetCollection<Client>($"{nameof(Client)}s");
        }

        public void Add(Client? client)
        {
            if (client == null) return;

            try
            {
                _clientsCollection.InsertOne(client);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding client");
                throw;
            }
        }

        public List<Client> GetAll()
        {
            try
            {
                return _clientsCollection.Find(_ => true).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all clients");
                throw;
            }
        }

        public Client? GetById(int id)
        {
            if (id <= 0) return null;

            return _clientsCollection.Find(c => c.Id == id).FirstOrDefault();
        }

        public void Delete(int id)
        {
            if (id <= 0) return;

            _clientsCollection.DeleteOne(c => c.Id == id);
        }
    }
}

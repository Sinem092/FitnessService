using System.Collections.Concurrent;
using FitnessService.DL.Interfaces;
using FitnessService.Models.Entities;

namespace FitnessService.DL.Repositories
{
    public class InMemoryClientRepository : IClientRepository
    {
        private static readonly ConcurrentDictionary<int, Client> Store = new();
        private static int _nextId = 1;

        public void Add(Client? client)
        {
            if (client == null) return;
            if (client.Id == 0)
            {
                client.Id = Interlocked.Increment(ref _nextId);
            }
            Store[client.Id] = new Client { Id = client.Id, Name = client.Name, Email = client.Email };
        }

        public List<Client> GetAll() => Store.Values.OrderBy(c => c.Id).ToList();

        public Client? GetById(int id) => Store.TryGetValue(id, out var c) ? c : null;

        public void Delete(int id) => Store.TryRemove(id, out _);
    }
}

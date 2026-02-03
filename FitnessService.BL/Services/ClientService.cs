using FitnessService.BL.Interfaces;
using FitnessService.DL.Interfaces;
using FitnessService.Models.Entities;

namespace FitnessService.BL.Services
{
    internal class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public void Add(Client? client)
        {
            if (client == null) return;

            if (client.Id == 0)
            {
                var allClients = _clientRepository.GetAll();
                client.Id = allClients.Count > 0 ? allClients.Max(c => c.Id) + 1 : 1;
            }

            _clientRepository.Add(client);
        }

        public List<Client> GetAll()
        {
            return _clientRepository.GetAll();
        }

        public Client? GetById(int id)
        {
            return _clientRepository.GetById(id);
        }

        public void Delete(int id)
        {
            _clientRepository.Delete(id);
        }
    }
}

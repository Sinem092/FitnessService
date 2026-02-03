using FitnessService.Models.Entities;

namespace FitnessService.DL.Interfaces
{
    public interface IClientRepository
    {
        void Add(Client? client);
        List<Client> GetAll();
        Client? GetById(int id);
        void Delete(int id);
    }
}

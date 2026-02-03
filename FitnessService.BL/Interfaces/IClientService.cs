using FitnessService.Models.Entities;

namespace FitnessService.BL.Interfaces
{
    public interface IClientService
    {
        void Add(Client? client);
        List<Client> GetAll();
        Client? GetById(int id);
        void Delete(int id);
    }
}

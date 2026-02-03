using FitnessService.BL.Interfaces;
using FitnessService.BL.Services;
using FitnessService.DL.Interfaces;
using FitnessService.Models.Entities;
using Moq;

namespace FitnessService.Tests
{
    public class ClientServiceTests
    {
        private readonly Mock<IClientRepository> _clientRepositoryMock;
        private readonly IClientService _clientService;

        public ClientServiceTests()
        {
            _clientRepositoryMock = new Mock<IClientRepository>();
            _clientService = new ClientService(_clientRepositoryMock.Object);
        }

        [Fact]
        public void Add_ShouldGenerateId_WhenIdIsZero()
        {
            var client = new Client
            {
                Id = 0,
                Name = "Test Client",
                Email = "test@example.com"
            };

            var existingClients = new List<Client>
            {
                new Client { Id = 1, Name = "Client 1", Email = "client1@example.com" }
            };

            _clientRepositoryMock.Setup(r => r.GetAll()).Returns(existingClients);

            _clientService.Add(client);

            Assert.Equal(2, client.Id);
            _clientRepositoryMock.Verify(r => r.Add(It.Is<Client>(c => c.Id == 2)), Times.Once);
        }

        [Fact]
        public void GetById_ShouldReturnClient_WhenClientExists()
        {
            var clientId = 1;
            var expectedClient = new Client
            {
                Id = clientId,
                Name = "Test Client",
                Email = "test@example.com"
            };

            _clientRepositoryMock.Setup(r => r.GetById(clientId)).Returns(expectedClient);

            var result = _clientService.GetById(clientId);

            Assert.NotNull(result);
            Assert.Equal(clientId, result.Id);
            _clientRepositoryMock.Verify(r => r.GetById(clientId), Times.Once);
        }

        [Fact]
        public void Delete_ShouldCallRepositoryDelete()
        {
            var clientId = 1;

            _clientService.Delete(clientId);

            _clientRepositoryMock.Verify(r => r.Delete(clientId), Times.Once);
        }
    }
}

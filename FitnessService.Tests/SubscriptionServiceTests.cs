using FitnessService.BL.Interfaces;
using FitnessService.BL.Services;
using FitnessService.DL.Interfaces;
using FitnessService.Models.Entities;
using Moq;

namespace FitnessService.Tests
{
    public class SubscriptionServiceTests
    {
        private readonly Mock<ISubscriptionRepository> _subscriptionRepositoryMock;
        private readonly Mock<IClientRepository> _clientRepositoryMock;
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionServiceTests()
        {
            _subscriptionRepositoryMock = new Mock<ISubscriptionRepository>();
            _clientRepositoryMock = new Mock<IClientRepository>();
            _subscriptionService = new SubscriptionService(
                _subscriptionRepositoryMock.Object,
                _clientRepositoryMock.Object);
        }

        [Fact]
        public void CreateSubscription_ShouldReturnSubscription_WhenClientExists()
        {
            var clientId = 1;
            var startDate = DateTime.Now;
            var endDate = DateTime.Now.AddMonths(1);
            var planType = "Monthly";

            var client = new Client
            {
                Id = clientId,
                Name = "Test Client",
                Email = "test@example.com"
            };

            _clientRepositoryMock.Setup(r => r.GetById(clientId)).Returns(client);
            _subscriptionRepositoryMock.Setup(r => r.GetAllSubscriptions()).Returns(new List<Subscription>());

            var result = _subscriptionService.CreateSubscription(clientId, startDate, endDate, planType);

            Assert.NotNull(result);
            Assert.Equal(clientId, result.Client.Id);
            Assert.True(result.IsActive);
            Assert.Equal(planType, result.PlanType);
            _subscriptionRepositoryMock.Verify(r => r.AddSubscription(It.IsAny<Subscription>()), Times.Once);
        }

        [Fact]
        public void CreateSubscription_ShouldReturnNull_WhenClientDoesNotExist()
        {
            var clientId = 999;
            _clientRepositoryMock.Setup(r => r.GetById(clientId)).Returns((Client?)null);

            var result = _subscriptionService.CreateSubscription(
                clientId,
                DateTime.Now,
                DateTime.Now.AddMonths(1),
                "Monthly");

            Assert.Null(result);
            _subscriptionRepositoryMock.Verify(r => r.AddSubscription(It.IsAny<Subscription>()), Times.Never);
        }

        [Fact]
        public void DeactivateSubscription_ShouldMarkSubscriptionAsInactive()
        {
            var subscriptionId = 1;
            var subscription = new Subscription
            {
                Id = subscriptionId,
                Client = new Client { Id = 1, Name = "Test", Email = "test@test.com" },
                StartDate = DateTime.Now.AddDays(-1),
                EndDate = DateTime.Now.AddMonths(1),
                PlanType = "Monthly",
                IsActive = true
            };

            _subscriptionRepositoryMock.Setup(r => r.GetSubscriptionById(subscriptionId)).Returns(subscription);

            _subscriptionService.DeactivateSubscription(subscriptionId);

            Assert.False(subscription.IsActive);
            _subscriptionRepositoryMock.Verify(r => r.UpdateSubscription(It.Is<Subscription>(s => !s.IsActive)), Times.Once);
        }
    }
}

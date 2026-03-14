using Xunit;
using DelightAppartment.Core.Models;
using DelightAppartment.Core.Services;
using Moq;
using System.Collections.Generic;

namespace DelightAppartment.Tests
{
    public class ApartmentRequestTests
    {
        private readonly Mock<IRequestService> _requestServiceMock;

        public ApartmentRequestTests()
        {
            _requestServiceMock = new Mock<IRequestService>();
        }

        [Fact]
        public void CreateRequest_ShouldAddRequest()
        {
            var request = new ApartmentRequest
            {
                Id = 1,
                RequestDate = DateTime.Now,
                Status = "Pending",
                Details = "Request for a new apartment"
            };

            _requestServiceMock.Setup(service => service.CreateRequest(request)).Returns(request);

            var result = _requestServiceMock.Object.CreateRequest(request);

            Assert.NotNull(result);
            Assert.Equal(request.Id, result.Id);
        }

        [Fact]
        public void GetRequestById_ShouldReturnRequest()
        {
            var request = new ApartmentRequest
            {
                Id = 1,
                RequestDate = DateTime.Now,
                Status = "Pending",
                Details = "Request for a new apartment"
            };

            _requestServiceMock.Setup(service => service.GetRequestById(1)).Returns(request);

            var result = _requestServiceMock.Object.GetRequestById(1);

            Assert.NotNull(result);
            Assert.Equal(request.Id, result.Id);
        }

        [Fact]
        public void GetAllRequests_ShouldReturnAllRequests()
        {
            var requests = new List<ApartmentRequest>
            {
                new ApartmentRequest { Id = 1, RequestDate = DateTime.Now, Status = "Pending", Details = "Request 1" },
                new ApartmentRequest { Id = 2, RequestDate = DateTime.Now, Status = "Approved", Details = "Request 2" }
            };

            _requestServiceMock.Setup(service => service.GetAllRequests()).Returns(requests);

            var result = _requestServiceMock.Object.GetAllRequests();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }
    }
}
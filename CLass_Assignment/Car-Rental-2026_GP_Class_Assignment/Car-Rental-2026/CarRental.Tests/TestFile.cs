using Xunit;
using Moq;
using DAL;
using Models;
using DAL.Exceptions;

namespace CarRentalApp.Tests
{
    public class VehicleTests
    {
        [Fact]
        public void GetVehicle_Success_Test()
        {
          
            var mockRepo = new Mock<IVehicleRepository>();
            var expectedVehicle = new Vehicle { VehicleID = 1, Brand = "Toyota", Model = "Camry" };
            mockRepo.Setup(repo => repo.GetById(1)).Returns(expectedVehicle);

       
            var result = mockRepo.Object.GetById(1);

            Assert.Equal("Toyota", result.Brand);
        }

        [Fact]
     
        public void GetVehicle_ThrowsException_Test()
        {
            var mockRepo = new Mock<IVehicleRepository>();
            mockRepo.Setup(repo => repo.GetById(999))
                    .Throws(new VehicleNotFoundException("Vehicle not found"));

         
            Assert.Throws<VehicleNotFoundException>(() => mockRepo.Object.GetById(999));
        }
    }
}
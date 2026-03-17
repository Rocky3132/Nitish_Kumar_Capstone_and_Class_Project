using MyModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyModelTest
{
    using Moq;
    using Xunit;

       public class CalculatorTests
    {
       
        public void Add_TwoNumbers_ReturnsCorrectSum()
        {
            // Arrange
            var calc = new Calculator();

            // Act
            var result = calc.Add(2, 3);

            // Assert
            Assert.Equal(5, result);
        }
       [ Fact]
    public void HasUsers_ReturnsTrue_WhenCountGreaterThanZero()
        {
            // Arrange
            var mockRepo = new Mock<IUserInfo>();
            mockRepo.Setup(r => r.GetUserCount()).Returns(5);

            var service = new UserService(mockRepo.Object);

            // Act
            var result = service.HasUsers();

            // Assert
            Assert.True(result);
        }
    }
}


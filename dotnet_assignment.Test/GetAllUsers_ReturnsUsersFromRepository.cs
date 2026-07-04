using dotnet_Assignment.Models;
using dotnet_Assignment.Repositories;
using dotnet_Assignment.Services;
using Moq;

namespace dotnet_assignment.Test;

public class UserServicesTests
{
    [Fact]
    public void GetAllUsers_ReturnsUsersFromRepository()
    {
        // Arrange
        var expectedUsers = new List<User>
        {
            new() { Id = 1, Name = "Leanne Graham", Username = "Bret", Email = "sincere@april.biz" },
            new() { Id = 2, Name = "Ervin Howell", Username = "Antonette", Email = "shanna@melissa.tv" }
        };

        var mockRepository = new Mock<IUserRepository>();
        mockRepository
            .Setup(repo => repo.GetAll())
            .Returns(expectedUsers);

        var service = new UserServices(mockRepository.Object);

        // Act
        var result = service.GetAllUsers().ToList();

        // Assert
        Assert.Equal(expectedUsers.Count, result.Count);
        Assert.Collection(result,
            user => Assert.Equal(expectedUsers[0].Id, user.Id),
            user => Assert.Equal(expectedUsers[1].Id, user.Id));
        mockRepository.Verify(repo => repo.GetAll(), Times.Once);
    }
}
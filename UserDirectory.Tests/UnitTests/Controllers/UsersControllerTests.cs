using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UserDirectory.Api.Controllers;
using UserDirectory.Application.DTO_s;
using UserDirectory.Application.Interfaces.services;
using Xunit;

namespace UserDirectory.Tests.UnitTests.Controllers
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserService>
            _mockService;

        private readonly UsersController
            _controller;

        public UsersControllerTests()
        {
            _mockService =
                new Mock<IUserService>();

            _controller =
                new UsersController(
                    _mockService.Object);
        }

        [Fact]
        public async Task GetUsers_ShouldReturnOkResult()
        {
            // Arrange

            var users =
                new List<UserResponseDto>
                {
                    new UserResponseDto
                    {
                        Id = 1,
                        Name = "John",
                        Age = 25,
                        City = "Bangalore",
                        State = "Karnataka",
                        Pincode = "560001"
                    }
                };

            _mockService
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(users);

            // Act

            var result =
                await _controller.GetUsers();

            // Assert

            result.Should()
                .BeOfType<OkObjectResult>();

            var okResult =
                result as OkObjectResult;

            okResult!.Value.Should()
                .NotBeNull();

            var returnedUsers =
                okResult.Value as IEnumerable<UserResponseDto>;

            returnedUsers!.Count()
                .Should().Be(1);
        }

        [Fact]
        public async Task CreateUser_ShouldReturnOkResult()
        {
            // Arrange

            var dto =
                new CreateUserDto
                {
                    Name = "John",
                    Age = 25,
                    City = "Bangalore",
                    State = "Karnataka",
                    Pincode = "560001"
                };

            var createdUser =
                new UserResponseDto
                {
                    Id = 1,
                    Name = dto.Name,
                    Age = dto.Age,
                    City = dto.City,
                    State = dto.State,
                    Pincode = dto.Pincode
                };

            _mockService
                .Setup(x => x.CreateAsync(dto))
                .ReturnsAsync(createdUser);

            // Act

            var result =
                await _controller.CreateUser(dto);

            // Assert

            result.Should()
                .BeOfType<OkObjectResult>();

            var okResult =
                result as OkObjectResult;

            okResult!.Value.Should()
                .NotBeNull();

            var returnedUser =
                okResult.Value as UserResponseDto;

            returnedUser!.Name
                .Should().Be("John");
        }
    }
}
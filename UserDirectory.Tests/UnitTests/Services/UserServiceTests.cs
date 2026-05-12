using FluentAssertions;
using Moq;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using UserDirectory.Core.Models;
using UserDirectory.Application.Interfaces.Repositories;
using UserDirectory.Application.Services;
using Xunit;
using UserDirectory.Application.DTO_s;

namespace UserDirectory.Tests.UnitTests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository>
            _mockRepository;

        private readonly Mock<IMapper>
            _mockMapper;

        private readonly UserService _service;

        public UserServiceTests()
        {
            _mockRepository =
                new Mock<IUserRepository>();

            _mockMapper =
                new Mock<IMapper>();

            _service =
                new UserService(
                    _mockRepository.Object,
                    _mockMapper.Object);
        }

        [Fact]
        public async Task GetAllUsersAsync_ShouldReturnUsers()
        {
            // Arrange

            var users = new List<User>
            {
                new User
                {
                    Id = 1,
                    Name = "John",
                    Age = 25,
                    City = "Bangalore",
                    State = "Karnataka",
                    Pincode = "560001"
                }
            };

            _mockRepository
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(users);

            // set up mapper to return corresponding DTOs
            _mockMapper
                .Setup(m => m.Map<IEnumerable<UserResponseDto>>(It.IsAny<IEnumerable<User>>()))
                .Returns((IEnumerable<User> src) => src.Select(u => new UserResponseDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Age = u.Age,
                    City = u.City,
                    State = u.State,
                    Pincode = u.Pincode
                }).ToList());

            // Act

            var result =
                await _service.GetAllAsync();

            // Assert

            result.Should().NotBeNull();

            result.Count().Should().Be(1);

            result.First().Name
                .Should().Be("John");
        }
    }
}
using AirportOpsMVC.Dto.Airline;
using AirportOpsMVC.Implementation;
using AirportOpsMVC.Interface;
using AirportOpsMVC.Models;
using Moq;

namespace AirportOpsMVC.Tests.Implementation
{
    public class AirlineServiceTests
    {
        private readonly Mock<IGenericRepository<Airline>> _mockRepository;
        private readonly AirlineService _service;

        public AirlineServiceTests()
        {
            _mockRepository = new Mock<IGenericRepository<Airline>>();

            _service = new AirlineService(_mockRepository.Object);
        }

        // 1. Test GetAllAsync
        [Fact]
        public async Task GetAllAsync_ReturnsAllAirlines()
        {
            // Arrange
            var airlines = new List<Airline>
            {
                new Airline
                {
                    Id = 1,
                    Name = "PIA",
                    Code = "PK",
                    IsActive = true
                },
                new Airline
                {
                    Id = 2,
                    Name = "Emirates",
                    Code = "EK",
                    IsActive = true
                }
            };

            _mockRepository
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(airlines);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Equal("PIA", result.First().Name);
            Assert.Equal("EK", result.Last().Code);
        }

        // 2. Test GetByIdAsync - Success
        [Fact]
        public async Task GetByIdAsync_ReturnsAirline_WhenExists()
        {
            // Arrange
            var airline = new Airline
            {
                Id = 1,
                Name = "PIA",
                Code = "PK",
                IsActive = true
            };

            _mockRepository
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(airline);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("PIA", result.Name);
            Assert.Equal("PK", result.Code);
            Assert.True(result.IsActive);
        }

        // 3. Test GetByIdAsync - Not Found
        [Fact]
        public async Task GetByIdAsync_ThrowsException_WhenNotFound()
        {
            // Arrange
            _mockRepository
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync((Airline)null!);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _service.GetByIdAsync(1));
        }

        // 4. Test AddAsync
        [Fact]
        public async Task AddAsync_AddsAirlineSuccessfully()
        {
            // Arrange
            var dto = new CreateAirlineDto
            {
                Name = "PIA",
                Code = "PK",
                IsActive = true
            };

            Airline? addedAirline = null;

            _mockRepository
                .Setup(x => x.AddAsync(It.IsAny<Airline>()))
                .Callback<Airline>(airline => addedAirline = airline)
                .Returns(Task.CompletedTask);

            _mockRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            await _service.AddAsync(dto);

            // Assert
            Assert.NotNull(addedAirline);
            Assert.Equal("PIA", addedAirline.Name);
            Assert.Equal("PK", addedAirline.Code);
            Assert.True(addedAirline.IsActive);

            _mockRepository.Verify(
                x => x.SaveChangesAsync(), Times.Once);
        }

        // 5. Test UpdateAsync - Success
        [Fact]
        public async Task UpdateAsync_UpdatesAirlineSuccessfully()
        {
            // Arrange
            var airline = new Airline
            {
                Id = 1,
                Name = "Old Name",
                Code = "OLD",
                IsActive = false
            };

            var dto = new UpdateAirlineDto
            {
                Id = 1,
                Name = "New Name",
                Code = "NEW",
                IsActive = true
            };

            _mockRepository
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(airline);

            _mockRepository
                .Setup(x => x.UpdateAsync(airline))
                .Returns(Task.CompletedTask);

            _mockRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.UpdateAsync(1, dto);

            // Assert
            Assert.True(result);
            Assert.Equal("New Name", airline.Name);
            Assert.Equal("NEW", airline.Code);
            Assert.True(airline.IsActive);

            _mockRepository.Verify(
                x => x.UpdateAsync(airline), Times.Once);

            _mockRepository.Verify(
                x => x.SaveChangesAsync(), Times.Once);
        }

        // 6. Test UpdateAsync - Not Found
        [Fact]
        public async Task UpdateAsync_ThrowsException_WhenNotFound()
        {
            // Arrange
            var dto = new UpdateAirlineDto
            {
                Id = 1,
                Name = "New Name",
                Code = "NEW",
                IsActive = true
            };

            _mockRepository
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync((Airline)null!);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _service.UpdateAsync(1, dto));
        }

        // 7. Test DeleteAsync - Success
        [Fact]
        public async Task DeleteAsync_DeletesAirlineSuccessfully()
        {
            // Arrange
            var airline = new Airline
            {
                Id = 1,
                Name = "PIA",
                Code = "PK",
                IsActive = true
            };

            _mockRepository
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(airline);

            _mockRepository
                .Setup(x => x.DeleteAsync(airline))
                .Returns(Task.CompletedTask);

            _mockRepository
                .Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.DeleteAsync(1);

            // Assert
            Assert.True(result);

            _mockRepository.Verify(
                x => x.DeleteAsync(airline), Times.Once);

            _mockRepository.Verify(
                x => x.SaveChangesAsync(), Times.Once);
        }

        // 8. Test DeleteAsync - Not Found
        [Fact]
        public async Task DeleteAsync_ThrowsException_WhenNotFound()
        {
            // Arrange
            _mockRepository
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync((Airline)null!);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _service.DeleteAsync(1));
        }
    }
}

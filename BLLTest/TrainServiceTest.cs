using Xunit;
using Moq;
using DAL.Interfaces;
using DAL.Entities;
using BLL.Services;
using BLL.Exceptions;

namespace TestBLL
{
    public class TrainServiceTests
    {
        private readonly Mock<IEntityContext> _context;
        private readonly TrainService _service;

        public TrainServiceTests()
        {
            _context = new Mock<IEntityContext>();
            _service = new TrainService(_context.Object);
        }

        [Fact]
        public void AddTrain_ShouldCreateTrain()
        {
            // Arrange
            string name = "Intercity";

            // Act
            var result = _service.AddTrain(name);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Intercity", result.Name);

            _context.Verify(c => c.AddTrain(It.IsAny<TrainEntity>()), Times.Once());
        }

        [Fact]
        public void AddTrain_EmptyName_ShouldThrow()
        {
            Assert.Throws<InvalidInputException>(() => _service.AddTrain(""));
        }

        [Fact]
        public void GetTrainById_ShouldReturnTrain()
        {
            // Arrange
            var entity = new TrainEntity { Id = "1", Name = "Express" };
            _context.Setup(c => c.GetTrainById("1")).Returns(entity);

            // Act
            var model = _service.GetTrainById("1");

            // Assert
            Assert.Equal("Express", model.Name);
        }

        [Fact]
        public void GetTrainById_NotFound_ShouldThrow()
        {
            _context.Setup(c => c.GetTrainById("1")).Returns((TrainEntity)null);

            Assert.Throws<EntityNotFoundException>(() => _service.GetTrainById("1"));
        }

        [Fact]
        public void DeleteTrain_NoBookings_ShouldDelete()
        {
            var train = new TrainEntity { Id = "1" };

            _context.Setup(c => c.GetTrainById("1")).Returns(train);
            _context.Setup(c => c.GetBookings).Returns(new List<BookingEntity>());

            _service.DeleteTrain("1");

            _context.Verify(c => c.RemoveTrain(train), Times.Once());
        }

        [Fact]
        public void DeleteTrain_WithBookings_ShouldThrow()
        {
            var train = new TrainEntity { Id = "1" };

            _context.Setup(c => c.GetTrainById("1")).Returns(train);
            _context.Setup(c => c.GetBookings).Returns(new List<BookingEntity>
            {
                new BookingEntity { TrainId = "1" }
            });

            Assert.Throws<InvalidInputException>(() => _service.DeleteTrain("1"));
        }

        [Fact]
        public void SearchTrains_ShouldReturnMatching()
        {
            _context.Setup(c => c.GetTrains).Returns(
                new List<TrainEntity>
                {
                    new TrainEntity { Name = "Kyiv Express" },
                    new TrainEntity { Name = "Odessa Night" }
                });

            var res = _service.SearchTrains("kyiv");

            Assert.Single(res);
        }
    }
}

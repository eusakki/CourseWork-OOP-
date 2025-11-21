using Xunit;
using Moq;
using System.Collections.Generic;
using System.Linq;
using DAL.Interfaces;
using DAL.Entities;
using BLL.Services;
using BLL.Exceptions;

namespace TestBLL
{
    public class WagonServiceTests
    {
        private readonly Mock<IEntityContext> _ctx;
        private readonly TrainService _service;

        public WagonServiceTests()
        {
            _ctx = new Mock<IEntityContext>();
            _service = new TrainService(_ctx.Object);
        }

        [Fact]
        public void AddWagon_ShouldCreateWagonWithSeats()
        {
            // arrange
            var trainEntity = new TrainEntity { Id = "T1", Wagons = new List<WagonEntity>() };
            _ctx.Setup(c => c.GetTrainById("T1")).Returns(trainEntity);
            _ctx.Setup(c => c.AddWagon("T1", It.IsAny<WagonEntity>()));

            // act
            var wagonModel = _service.AddWagon("T1", "W1", 3);

            // assert
            Assert.Equal("W1", wagonModel.Id);
            Assert.Equal(3, wagonModel.Seats.Count);
            _ctx.Verify(c => c.AddWagon("T1", It.IsAny<WagonEntity>()), Times.Once);
        }

        [Fact]
        public void AddWagon_InvalidSeats_Throws()
        {
            Assert.Throws<InvalidInputException>(() => _service.AddWagon("T1", "W1", 0));
        }

        [Fact]
        public void RemoveWagon_WithBookedSeat_Throws()
        {
            var trainEntity = new TrainEntity
            {
                Id = "T1",
                Wagons = new List<WagonEntity>
                {
                    new WagonEntity
                    {
                        Id = "W1",
                        Seats = new List<SeatEntity>
                        {
                            new SeatEntity { Number = 1, Status = SeatStatus.Booked }
                        }
                    }
                }
            };

            _ctx.Setup(c => c.GetTrainById("T1")).Returns(trainEntity);

            Assert.Throws<WagonHasBookedSeatsException>(() => _service.RemoveWagon("T1", "W1"));
        }

        [Fact]
        public void GetSeats_ReturnsSeats()
        {
            var wagonEntity = new WagonEntity
            {
                Id = "W1",
                Seats = new List<SeatEntity>
                {
                    new SeatEntity { Number = 1, Status = SeatStatus.Free },
                    new SeatEntity { Number = 2, Status = SeatStatus.Booked }
                }
            };

            _ctx.Setup(c => c.GetWagonById("T1", "W1")).Returns(wagonEntity);

            var seats = _service.GetSeats("T1", "W1").ToList();

            Assert.Equal(2, seats.Count);
            Assert.Contains(seats, s => s.Number == 2 && s.Status == BLL.Models.SeatStatus.Booked);
        }
    }
}

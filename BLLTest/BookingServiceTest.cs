using Xunit;
using Moq;
using System.Collections.Generic;
using DAL.Interfaces;
using DAL.Entities;
using BLL.Services;
using BLL.Exceptions;
using System;

namespace TestBLL
{
    public class BookingServiceTests
    {
        private readonly Mock<IEntityContext> _ctx;
        private readonly BookingService _service;

        public BookingServiceTests()
        {
            _ctx = new Mock<IEntityContext>();
            _service = new BookingService(_ctx.Object);
        }

        [Fact]
        public void AddBooking_BasicCreatesBookingAndMarksSeatBooked()
        {
            // Arrange
            var train = new TrainEntity
            {
                Id = "T1",
                Wagons = new List<WagonEntity>
                {
                    new WagonEntity
                    {
                        Id = "W1",
                        Seats = new List<SeatEntity>
                        {
                            new SeatEntity { Number = 1, Status = SeatStatus.Free }
                        }
                    }
                }
            };

            _ctx.Setup(c => c.GetTrainById("T1")).Returns(train);
            _ctx.Setup(c => c.AddBooking(It.IsAny<BookingEntity>()));

            // Act
            var bk = _service.AddBooking("T1", "W1", 1, "John Doe");

            // Assert
            Assert.Equal("T1", bk.TrainId);
            Assert.Equal("W1", bk.WagonId);
            Assert.Equal(1, bk.SeatNumber);

            // seat in train entity should be marked booked (DAL seat)
            Assert.Equal(SeatStatus.Booked, train.Wagons.First().Seats.First().Status);
            _ctx.Verify(c => c.AddBooking(It.IsAny<BookingEntity>()), Times.Once);
        }

        [Fact]
        public void CancelBooking_FreesSeatAndRemovesBooking()
        {
            var bookingEntity = new BookingEntity
            {
                Id = "B1",
                TrainId = "T1",
                WagonId = "W1",
                SeatNumber = 1
            };

            var train = new TrainEntity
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

            _ctx.Setup(c => c.GetBookingById("B1")).Returns(bookingEntity);
            _ctx.Setup(c => c.GetTrainById("T1")).Returns(train);
            _ctx.Setup(c => c.RemoveBooking(bookingEntity));

            // Act
            _service.CancelBooking("B1");

            // Assert
            Assert.Equal(SeatStatus.Free, train.Wagons.First().Seats.First().Status);
            _ctx.Verify(c => c.RemoveBooking(bookingEntity), Times.Once);
        }

        [Fact]
        public void ChangeBooking_ChangeToAlreadyBookedSeat_Throws()
        {
            var bookingEntity = new BookingEntity
            {
                Id = "B1",
                TrainId = "T1",
                WagonId = "W1",
                SeatNumber = 1
            };

            // old train/wagon with current booking
            var oldTrain = new TrainEntity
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

            // new target train/wagon with seat already booked
            var newTrain = new TrainEntity
            {
                Id = "T2",
                Wagons = new List<WagonEntity>
                {
                    new WagonEntity
                    {
                        Id = "W2",
                        Seats = new List<SeatEntity>
                        {
                            new SeatEntity { Number = 2, Status = SeatStatus.Booked }
                        }
                    }
                }
            };

            _ctx.Setup(c => c.GetBookingById("B1")).Returns(bookingEntity);
            _ctx.Setup(c => c.GetTrainById("T1")).Returns(oldTrain);
            _ctx.Setup(c => c.GetTrainById("T2")).Returns(newTrain);

            Assert.Throws<SeatAlreadyBookedException>(() => _service.ChangeBooking("B1", "T2", "W2", 2));
        }
    }
}

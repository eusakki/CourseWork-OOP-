using System;
using DAL.Entities;
using DAL.Interfaces;
using BLL.Models;
using BLL.Exceptions;
using BLL.MappersForBLL;
using System.Dynamic;

namespace BLL.Services
{
    public class BookingService : IBookingService
    {
        private readonly IEntityContext _context;

        public BookingService(IEntityContext context)
        {
            _context = context;
        }

        public BookingModel AddBooking(string trainId, string wagonId, int seatNumber, string passengerName)
        {
            if (string.IsNullOrWhiteSpace(passengerName)) throw new InvalidInputException("Passenger name cannot be empty.");

            //get entities
            var train = _context.GetTrainById(trainId) ?? throw new EntityNotFoundException("Train not found.");
            var wagon = train.Wagons.FirstOrDefault(w => w.Id == wagonId) ?? throw new EntityNotFoundException("Wagon not found.");
            var seat = wagon.Seats.FirstOrDefault(s => s.Number == seatNumber) ?? throw new SeatNotFoundException("Seat not found.");

            if (seat.Status == DAL.Entities.SeatStatus.Booked)
                throw new SeatAlreadyBookedException("Seat is already booked.");

            seat.Status = DAL.Entities.SeatStatus.Booked;
            _context.UpdateWagon(trainId, wagon); //updates train inside provider

            var booking = new BookingModel
            {
                Id = Guid.NewGuid().ToString(),
                TrainId = trainId,
                WagonId = wagonId,
                SeatNumber = seatNumber,
                PassengerName = passengerName,
                BookingDate = DateTime.Now
            };

            _context.AddBooking(booking.ToDAL());
            return booking;
        }

        public void CancelBooking(string bookingId)
        {
            var b = _context.GetBookingById(bookingId) ?? throw new EntityNotFoundException("Booking not found.");

            var train = _context.GetTrainById(b.TrainId) ?? throw new EntityNotFoundException("Train not found.");
            var wagon = train.Wagons.FirstOrDefault(w => w.Id == b.WagonId) ?? throw new EntityNotFoundException("Wagon not found.");
            var seat = wagon.Seats.FirstOrDefault(s => s.Number == b.SeatNumber) ?? throw new SeatNotFoundException("Seat not found.");

            //free seat
            seat.Status = DAL.Entities.SeatStatus.Free;
            _context.UpdateWagon(train.Id, wagon);

            _context.RemoveBooking(b);
        }

        public BookingModel ChangeBooking(string bookingId, string newTrainId, string newWagonId, int newSeatNumber)
        {
            var b = _context.GetBookingById(bookingId) ?? throw new EntityNotFoundException("Booking not found.");

            //free old seat
            var oldTrain = _context.GetTrainById(b.TrainId) ?? throw new EntityNotFoundException("Old train not found.");
            var oldWagon = oldTrain.Wagons.FirstOrDefault(w => w.Id == b.WagonId) ?? throw new EntityNotFoundException("Old wagon not found.");
            var oldSeat = oldWagon.Seats.FirstOrDefault(s => s.Number == b.SeatNumber) ?? throw new SeatNotFoundException("Old seat not found.");

            oldSeat.Status = DAL.Entities.SeatStatus.Free;
            _context.UpdateWagon(oldTrain.Id, oldWagon);

            //booking new seat
            var newTrain = _context.GetTrainById(newTrainId) ?? throw new EntityNotFoundException("New train not found.");
            var newWagon = newTrain.Wagons.FirstOrDefault(w => w.Id == newWagonId) ?? throw new EntityNotFoundException("New wagon not found.");
            var newSeat = newWagon.Seats.FirstOrDefault(s => s.Number == newSeatNumber) ?? throw new SeatNotFoundException("New seat not found.");

            if (newSeat.Status == DAL.Entities.SeatStatus.Booked)
                throw new SeatAlreadyBookedException("New seat is already booked.");

            newSeat.Status = DAL.Entities.SeatStatus.Booked;
            _context.UpdateWagon(newTrain.Id, newWagon);

            //update booking
            b.TrainId = newTrainId;
            b.WagonId = newWagonId;
            b.SeatNumber = newSeatNumber;
            b.BookingDate = DateTime.UtcNow;

            _context.UpdateBooking(b);
            return b.ToBLL();
        }

        public BookingModel GetBooking(string bookingId)
        {
            var b = _context.GetBookingById(bookingId) ?? throw new EntityNotFoundException("Booking not found.");
            return b.ToBLL();
        }

        public BookingModel GetBookingById(string bookingId)
        {
            var booking = _context.GetBookingById(bookingId) ?? throw new EntityNotFoundException("Booking not found.");
            return booking.ToBLL();
        }

        public IEnumerable<BookingModel> SearchBookingByDate(DateTime date)
        {
            var all = _context.GetBookings;
            return all.Where(x => x.BookingDate.Date == date.Date).Select(x => x.ToBLL());
        }
        
    }
}

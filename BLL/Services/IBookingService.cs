using System;
using BLL.Models;

namespace BLL.Services
{
    public interface IBookingService
    {
        BookingModel AddBooking(string trainId, string wagonId, int seatNumber, string passengerName);
        void CancelBooking(string bookingId);
        BookingModel ChangeBooking(string bookingId, string newTrainId, string newWagonId, int newSeatNumber);
        BookingModel GetBookingById(string bookingId);
        IEnumerable<BookingModel> SearchBookingByDate(DateTime date);
    }
}

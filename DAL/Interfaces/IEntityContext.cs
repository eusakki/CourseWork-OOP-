using System;
using DAL.Entities;

namespace DAL.Interfaces
{
    public interface IEntityContext
    {
        // TRAINS
        List<TrainEntity> GetTrains { get; }
        void SaveTrains(List<TrainEntity> trains);
        void AddTrain(TrainEntity train);
        TrainEntity? GetTrainById(string trainId);
        void RemoveTrain(TrainEntity train);
        void UpdateTrain(TrainEntity train);

        // WAGONS (всередині потяга)
        WagonEntity? GetWagonById(string trainId, string wagonId);
        void AddWagon(string trainId, WagonEntity wagon);
        void RemoveWagon(string trainId, string wagonId);
        void UpdateWagon(string trainId, WagonEntity wagon);

        // SEATS (всередині вагону)
        SeatEntity? GetSeat(string trainId, string wagonId, int seatNumber);
        void UpdateSeat(string trainId, string wagonId, SeatEntity seat);

        // BOOKINGS
        List<BookingEntity> GetBookings { get; }
        void SaveBookings(List<BookingEntity> bookings);
        void AddBooking(BookingEntity booking);
        BookingEntity? GetBookingById(string bookingId);
        void RemoveBooking(BookingEntity booking);
        void UpdateBooking(BookingEntity booking);
    }
}
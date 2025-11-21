using System;
using DAL;
using DAL.Interfaces;
using DAL.Entities;

namespace DAL
{
    public class EntityContext : IEntityContext
    {
        private readonly IProvider<TrainEntity> _trainProvider;
        private readonly IProvider<BookingEntity> _bookingProvider;

        public EntityContext(IProvider<TrainEntity> trainProvider, IProvider<BookingEntity> bookingProvider)
        {
            _trainProvider = trainProvider;
            _bookingProvider = bookingProvider;
        }

        // TRAINS
        public List<TrainEntity> GetTrains => _trainProvider.Load();

        public void SaveTrains(List<TrainEntity> trains) => _trainProvider.Save(trains);

        public void AddTrain(TrainEntity train)
        {
            var trains = GetTrains;
            trains.Add(train);
            SaveTrains(trains);
        }

        public TrainEntity? GetTrainById(string trainId)
        {
            return GetTrains.FirstOrDefault(t => t.Id == trainId);
        }

        public void RemoveTrain(TrainEntity train)
        {
            var trains = GetTrains;
            trains.Remove(train);
            SaveTrains(trains);
        }

        public void UpdateTrain(TrainEntity train)
        {
            var trains = GetTrains;
            var index = trains.FindIndex(t => t.Id == train.Id);
            if (index != -1)
            {
                trains[index] = train;
                SaveTrains(trains);
            }
        }

        //WAGONS
        public WagonEntity? GetWagonById(string trainId, string wagonId)
        {
            var train = GetTrainById(trainId);
            return train?.Wagons.FirstOrDefault(w => w.Id == wagonId);
        }

        public void AddWagon(string trainId, WagonEntity wagon)
        {
            var train = GetTrainById(trainId);
            if (train != null)
            {
                train.Wagons.Add(wagon);
                UpdateTrain(train);
            }
        }

        public void RemoveWagon(string trainId, string wagonId)
        {
            var train = GetTrainById(trainId);
            if (train != null)
            {
                var wagon = train.Wagons.FirstOrDefault(w => w.Id == wagonId);
                if (wagon != null)
                {
                    train.Wagons.Remove(wagon);
                    UpdateTrain(train);
                }
            }
        }

        public void UpdateWagon(string trainId, WagonEntity wagon)
        {
            var train = GetTrainById(trainId);
            if (train != null)
            {
                var index = train.Wagons.FindIndex(w => w.Id == wagon.Id);
                if (index != -1)
                {
                    train.Wagons[index] = wagon;
                    UpdateTrain(train);
                }
            }
        }

        //SEATS
        public SeatEntity? GetSeat(string trainId, string wagonId, int seatNumber)
        {
            return GetWagonById(trainId, wagonId)?.Seats
                .FirstOrDefault(s => s.Number == seatNumber);
        }

        public void UpdateSeat(string trainId, string wagonId, SeatEntity seat)
        {
            var wagon = GetWagonById(trainId, wagonId);
            if (wagon != null)
            {
                var index = wagon.Seats.FindIndex(s => s.Number == seat.Number);
                if (index != -1)
                {
                    wagon.Seats[index] = seat;
                    UpdateWagon(trainId, wagon);
                }
            }
        }

        //BOOKINGS
        public List<BookingEntity> GetBookings => _bookingProvider.Load();

        public void SaveBookings(List<BookingEntity> bookings) => _bookingProvider.Save(bookings);

        public void AddBooking(BookingEntity booking)
        {
            var list = GetBookings;
            list.Add(booking);
            SaveBookings(list);
        }

        public BookingEntity? GetBookingById(string bookingId)
        {
            return GetBookings.FirstOrDefault(b => b.Id == bookingId);
        }

        public void RemoveBooking(BookingEntity booking)
        {
            var list = GetBookings;
            list.Remove(booking);
            SaveBookings(list);
        }

        public void UpdateBooking(BookingEntity booking)
        {
            var list = GetBookings;
            var index = list.FindIndex(b => b.Id == booking.Id);

            if (index != -1)
            {
                list[index] = booking;
                SaveBookings(list);
            }
        }
    }
}

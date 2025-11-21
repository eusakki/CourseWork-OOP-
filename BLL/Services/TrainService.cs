using System;
using DAL.Interfaces;
using BLL.Models;
using BLL.Exceptions;
using BLL.MappersForBLL;

namespace BLL.Services
{
    public class TrainService : ITrainService
    {
        private readonly IEntityContext _context;

        public TrainService(IEntityContext context)
        {
            _context = context;
        }

        public TrainModel AddTrain(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidInputException("Train name cannot be empty.");
            var train = new TrainModel { Id = Guid.NewGuid().ToString(),Name = name };
            _context.AddTrain(train.ToDAL());
            return train;
        }

        public void DeleteTrain(string trainId)
        {
            var entity = _context.GetTrainById(trainId) ?? throw new EntityNotFoundException("Train not found.");
            // Check if no bookings exist for this train
            var bookings = _context.GetBookings.Where(b => b.TrainId == trainId).ToList();
            if (bookings.Any())
                throw new InvalidInputException("Cannot delete train with exist bookings");

            _context.RemoveTrain(entity);
        }

        public IEnumerable<TrainModel> GetAllTrains()
        {
            return _context.GetTrains.Select(t => t.ToBLL());
        }

        public TrainModel GetTrainById(string trainId)
        {
            var t = _context.GetTrainById(trainId) ?? throw new EntityNotFoundException("Train not found");
            return t.ToBLL();
        }

        public WagonModel GetWagonById(string trainId, string wagonId)
        {
            var wagonEntity = _context.GetWagonById(trainId, wagonId) ?? throw new EntityNotFoundException("Wagon not found.");
            return wagonEntity.ToBLL();
        }

        public IEnumerable<(WagonModel wagon, double bookedPercent)> GetWagonsWithBookingPercentage(string trainId)
        {
            var t = _context.GetTrainById(trainId) ?? throw new EntityNotFoundException("Train not found");
            foreach (var w in t.Wagons)
            {
                var bllW = w.ToBLL();
                yield return (bllW, bllW.GetBookedPercentage());
            }
        }

        public WagonModel AddWagon(string trainId, string wagonId, int seatsCount)
        {
            if (seatsCount <= 0) throw new InvalidInputException("Seat count must be positive.");
            if (string.IsNullOrWhiteSpace(wagonId)) throw new InvalidInputException("Wagon ID cannot be empty.");

            var trainEntity = _context.GetTrainById(trainId) ?? throw new EntityNotFoundException("Train not found.");

            if (trainEntity.Wagons.Any(w => w.Id == wagonId))
                throw new DuplicateEntityException("Wagon with the same ID already exists in the train.");

            var wagon = new WagonModel { Id = wagonId };
            for (int i = 1; i <= seatsCount; i++) wagon.Seats.Add(new SeatModel { Number = i });

            _context.AddWagon(trainId, wagon.ToDAL());
            return wagon;
        }

        public void RemoveWagon(string trainId, string wagonId)
        {
            var trainEntity = _context.GetTrainById(trainId) ?? throw new EntityNotFoundException("Train not found.");
            var wagon = trainEntity.Wagons.FirstOrDefault(w => w.Id == wagonId) ?? throw new EntityNotFoundException("Wagon not found.");
            if (wagon.Seats.Any(s => s.Status == DAL.Entities.SeatStatus.Booked))
                throw new WagonHasBookedSeatsException("Cannot remove wagon that has booked seats");

            _context.RemoveWagon(trainId, wagonId);
        }

        public IEnumerable<SeatModel> GetSeats(string trainId, string wagonId)
        {
            var w = _context.GetWagonById(trainId, wagonId) ?? throw new EntityNotFoundException("Wagon not found.");
            return w.Seats.Select(s => s.ToBLL());
        }

        public IEnumerable<TrainModel> SearchTrains(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return Enumerable.Empty<TrainModel>();
            var lower = keyword.ToLowerInvariant();
            return _context.GetTrains
                .Where(t => (t.Name ?? string.Empty).ToLowerInvariant().Contains(lower))
                .Select(t => t.ToBLL());
        }
    }
}

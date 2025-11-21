using System;
using BLL.Models;

namespace BLL.Services
{
    public interface ITrainService
    {
        TrainModel AddTrain(string name);
        void DeleteTrain(string trainId);
        IEnumerable<TrainModel> GetAllTrains();
        TrainModel GetTrainById(string trainId);
        WagonModel GetWagonById(string trainId, string wagonId);
        IEnumerable<(WagonModel wagon, double bookedPercent)> GetWagonsWithBookingPercentage(string trainId);
        WagonModel AddWagon(string trainId, string wagonId, int seatsCount);
        void RemoveWagon(string trainId, string wagonId);
        IEnumerable<SeatModel> GetSeats(string trainId, string wagonId);
        IEnumerable<TrainModel> SearchTrains(string keyword);
    }
}

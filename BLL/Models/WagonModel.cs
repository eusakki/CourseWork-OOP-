using System;

namespace BLL.Models
{
    public class WagonModel
    {
        public string Id { get; set; }
        public List<SeatModel> Seats { get; set; } = new List<SeatModel>();

        public double GetBookedPercentage()
        {
            if (Seats == null || Seats.Count == 0) return 0.0;
            var booked = Seats.FindAll(s => s.Status == SeatStatus.Booked).Count;
            return 100.0 * booked / Seats.Count;
        }

        public bool HasAnyBookedSeats()
        {
            return Seats != null && Seats.Exists(s => s.Status == SeatStatus.Booked);
        }
    }
}

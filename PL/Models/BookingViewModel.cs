using System;

namespace PL.Models
{
    public class BookingViewModel
    {
        public string Id { get; set; }
        public string TrainId { get; set; }
        public string WagonId { get; set; }
        public int SeatNumber { get; set; }
        public string PassengerName { get; set; }
        public DateTime BookingDate { get; set; }
    }
}

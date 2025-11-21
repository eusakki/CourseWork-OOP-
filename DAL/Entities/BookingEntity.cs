using System;

namespace DAL.Entities
{
    public class BookingEntity
    {
        public string Id { get; set; }
        public string TrainId { get; set; }
        public string WagonId { get; set; }
        public int SeatNumber { get; set; }
        public string PassengerName { get; set; }
        public DateTime BookingDate { get; set; }
    }
}

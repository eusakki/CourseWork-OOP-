using System;

namespace DAL.Entities
{
    public class SeatEntity
    {
        public int Number { get; set; }
        public SeatStatus Status { get; set; } = SeatStatus.Free;
    }

    public enum SeatStatus { Free, Booked }
}

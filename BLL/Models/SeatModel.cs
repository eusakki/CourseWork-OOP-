using System;

namespace BLL.Models
{
    public class SeatModel
    {
        public int Number { get; set; }
        public SeatStatus Status { get; set; } = SeatStatus.Free;
    }

    public enum SeatStatus { Free, Booked }
}
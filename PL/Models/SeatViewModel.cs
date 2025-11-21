using System;

namespace PL.Models
{
    public class SeatViewModel
    {
        public int Number { get; set; }
        public SeatStatusView Status { get; set; } = SeatStatusView.Free;
    }

    public enum SeatStatusView { Free, Booked}
}

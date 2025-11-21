using System;

namespace PL.Models
{
    public class WagonViewModel
    {
        public string Id { get; set; }
        public List<SeatViewModel> Seats { get; set; } = new List<SeatViewModel>();
        public double BookedPercent { get; set; }
    }
}

using BLL.Models;
using PL.Models;
using System;

namespace PL.MappersForPL
{
    public static class SeatMapperPL
    {
        public static SeatViewModel ToPL(this SeatModel s)
        {
            return new SeatViewModel
            {
                Number = s.Number,
                Status = s.Status == SeatStatus.Booked ? SeatStatusView.Booked : SeatStatusView.Free
            };
        }
    }
}

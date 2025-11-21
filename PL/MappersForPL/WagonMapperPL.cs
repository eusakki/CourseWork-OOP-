using BLL.Models;
using PL.Models;
using System;

namespace PL.MappersForPL
{
    public static class WagonMapperPL
    {
        public static WagonViewModel ToPL(this WagonModel w)
        {
            return new WagonViewModel
            {
                Id = w.Id,
                Seats = w.Seats?.Select(x => x.ToPL()).ToList() ?? new List<SeatViewModel>(),
                BookedPercent = w.GetBookedPercentage()
            };
        }
    }
}

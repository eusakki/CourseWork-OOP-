using BLL.Models;
using PL.Models;
using System;

namespace PL.MappersForPL
{
    public static class BookingMapperPL
    {
        public static BookingViewModel ToPL(this BookingModel b)
        {
            return new BookingViewModel
            {
                Id = b.Id,
                TrainId = b.TrainId,
                WagonId = b.WagonId,
                SeatNumber = b.SeatNumber,
                PassengerName = b.PassengerName,
                BookingDate = b.BookingDate
            };
        }
    }
}

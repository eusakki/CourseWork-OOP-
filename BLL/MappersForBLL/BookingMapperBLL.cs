using System;
using DAL.Entities;
using BLL.Models;

namespace BLL.MappersForBLL
{
    public static class BookingMapperBLL
    {
        public static BookingEntity ToDAL(this BookingModel bll)
        {
            return new BookingEntity
            {
                Id = bll.Id,
                TrainId = bll.TrainId,
                WagonId = bll.WagonId,
                SeatNumber = bll.SeatNumber,
                PassengerName = bll.PassengerName,
                BookingDate = bll.BookingDate
            };
        }

        public static BookingModel ToBLL(this BookingEntity dal)
        {
            return new BookingModel
            {
                Id = dal.Id,
                TrainId = dal.TrainId,
                WagonId = dal.WagonId,
                SeatNumber = dal.SeatNumber,
                PassengerName = dal.PassengerName,
                BookingDate = dal.BookingDate
            };
        }
    }
}

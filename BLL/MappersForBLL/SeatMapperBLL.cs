using System;
using DAL.Entities;
using BLL.Models;

namespace BLL.MappersForBLL
{
    public static class SeatMapperBLL
    {
        public static SeatEntity ToDAL(this SeatModel bll)
        {
            return new SeatEntity
            {
                Number = bll.Number,
                Status = (DAL.Entities.SeatStatus) Enum.Parse(typeof(DAL.Entities.SeatStatus), bll.Status.ToString())
            };
        }

        public static SeatModel ToBLL(this SeatEntity dal)
        {
            return new SeatModel
            {
                Number = dal.Number,
                Status = Enum.TryParse<BLL.Models.SeatStatus>(dal.Status.ToString(), out var s) ? s : BLL.Models.SeatStatus.Free
            };
        }
    }
}

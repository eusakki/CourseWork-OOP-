using System;
using DAL.Entities;
using BLL.Models;

namespace BLL.MappersForBLL
{
    public static class WagonMapperBLL
    {
        public static WagonEntity ToDAL(this WagonModel bll)
        {
            return new WagonEntity
            {
                Id = bll.Id,
                Seats = bll.Seats?.Select(s => s.ToDAL()).ToList() ?? new List<SeatEntity>()
            };
        }

        public static WagonModel ToBLL(this WagonEntity dal)
        {
            return new WagonModel
            {
                Id = dal.Id,
                Seats = dal.Seats?.Select(s => s.ToBLL()).ToList() ?? new List<SeatModel>()
            };
        }
    }
}

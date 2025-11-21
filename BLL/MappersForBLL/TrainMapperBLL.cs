using System;
using DAL.Entities;
using BLL.Models;

namespace BLL.MappersForBLL
{
    public static class TrainMapperBLL
    {
        public static TrainEntity ToDAL(this TrainModel bll)
        {
            return new TrainEntity
            {
                Id = bll.Id,
                Name = bll.Name,
                Wagons = bll.Wagons?.Select(w => w.ToDAL()).ToList() ?? new List<WagonEntity>()
            };
        }

        public static TrainModel ToBLL(this TrainEntity dal)
        {
            return new TrainModel
            {
                Id = dal.Id,
                Name = dal.Name,
                Wagons = dal.Wagons?.Select(w => w.ToBLL()).ToList() ?? new List<WagonModel>()
            };
        }
    }
}

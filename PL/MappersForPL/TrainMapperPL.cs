using BLL.Models;
using PL.Models;
using System;

namespace PL.MappersForPL
{
    public static class TrainMapperPL
    {
        public static TrainViewModel ToPL(this TrainModel t)
        {
            return new TrainViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Wagons = t.Wagons?.Select(w => w.ToPL()).ToList() ?? new List<WagonViewModel>()
            };
        }
    }
}

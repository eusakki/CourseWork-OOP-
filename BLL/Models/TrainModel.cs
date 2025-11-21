using System;

namespace BLL.Models
{
    public class TrainModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<WagonModel> Wagons { get; set; } = new List<WagonModel>();
    }
}

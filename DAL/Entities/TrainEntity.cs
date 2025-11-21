using System;

namespace DAL.Entities
{
    public class TrainEntity
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<WagonEntity> Wagons { get; set; } = new List<WagonEntity>();
    }
}

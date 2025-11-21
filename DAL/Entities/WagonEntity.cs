using System;

namespace DAL.Entities
{
    public class WagonEntity
    {
        public string Id { get; set; }
        public List<SeatEntity> Seats { get; set; } = new List<SeatEntity>();
    }
}

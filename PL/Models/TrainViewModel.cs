using System;

namespace PL.Models
{
    public class TrainViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<WagonViewModel> Wagons { get; set; } = new List<WagonViewModel>();
    }
}

using System;
using DAL;
using DAL.Entities;
using DAL.Interfaces;
using BLL.Services;

namespace PL
{
    internal class Program
    {
        static void Main()
        {
            //Setup DAL(JSON storage)
            IProvider<TrainEntity> trainProvider = new JsonProvider<TrainEntity>("trains.json");
            IProvider<BookingEntity> bookingProvider = new JsonProvider<BookingEntity>("bookings.json");

            IEntityContext context = new EntityContext(trainProvider, bookingProvider);


            //Setup BLL services
            var trainService = new TrainService(context);
            var bookingService = new BookingService(context);

            //Run PL ConsoleMenu
            var consoleMenu = new ConsoleMenu(trainService, bookingService);
            consoleMenu.Run();
        }
    }
}

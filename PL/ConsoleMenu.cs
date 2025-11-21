using System;
using BLL.Services;
using PL.MappersForPL;
using PL.Models;
using BLL.Models;
using System.Runtime.CompilerServices;
using System.ComponentModel;

namespace PL
{
    public class ConsoleMenu
    {
        private readonly TrainService _trainService;
        private readonly BookingService _bookingService;

        public ConsoleMenu(TrainService trainService, BookingService bookingService)
        {
            _trainService = trainService;
            _bookingService = bookingService;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Train Booking System");
                Console.WriteLine("1. Manage Trains");
                Console.WriteLine("2. Manage Wagons/Seats");
                Console.WriteLine("3. Manage Bookings");
                Console.WriteLine("4. Search");
                Console.WriteLine("0. Exit");
                Console.Write("\nChoose option: ");

                switch (Console.ReadLine())
                {
                    case "1": TrainMenu(); break;
                    case "2": WagonMenu(); break;
                    case "3": BookingMenu(); break;
                    case "4": SearchMenu(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        //Train Menu
        private void TrainMenu()
        {
            Console.Clear();
            Console.WriteLine("Train Menu");
            Console.WriteLine("1. Add train");
            Console.WriteLine("2. Remove train");
            Console.WriteLine("3. Show all trains");
            Console.WriteLine("4. Show train info");
            Console.WriteLine("5. Show wagon with percentage of booked seats");
            Console.Write("\nChoose option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Enter train name: ");
                    var name = Console.ReadLine()!;
                    _trainService.AddTrain(name);
                    Console.WriteLine("Train added successfully.");
                    Console.WriteLine("Please Enter...");
                    Console.ReadLine();
                    break;
                case "2":
                    Console.Write("Enter train ID to delete: ");
                    _trainService.DeleteTrain(Console.ReadLine()!);
                    Console.WriteLine("Train deleted successfully.");
                    Console.WriteLine("Please Enter...");
                    Console.ReadLine();
                    break;
                case "3":
                    foreach (var t in _trainService.GetAllTrains())
                        Console.WriteLine($"{t.Id}: {t.Name}");
                    Console.WriteLine("Please Enter...");
                    Console.ReadLine();
                    break;
                case "4":
                    Console.Write("Enter train ID: ");
                    var tId = Console.ReadLine()!;
                    var train = _trainService.GetTrainById(tId);
                    if (train == null) { Console.WriteLine("Train not found."); break; }

                    var vm = train.ToPL();
                    Console.WriteLine($"\nTrain: {vm.Id} - {vm.Name}");
                    foreach (var w in vm.Wagons)
                        Console.WriteLine($"    Wagon {w.Id}: Seats = {w.Seats.Count}");
                    Console.WriteLine("Please Enter...");
                    Console.ReadLine();
                    break;
                case "5":
                    Console.Write("Enter train ID: ");
                    string id5 = Console.ReadLine()!;
                    var wagonsInfo = _trainService.GetWagonsWithBookingPercentage(id5);

                    foreach (var info in wagonsInfo)
                        Console.WriteLine($"Wagon {info.wagon} - {info.bookedPercent}% booked");
                    Console.WriteLine("Please Enter...");
                    Console.ReadLine();
                    break;
            }
        }

        //Wagon Menu
        private void WagonMenu()
        {
            Console.Clear();
            Console.WriteLine("Wagon Menu");
            Console.WriteLine("1. Add wagon to train");
            Console.WriteLine("2. Remove wagon from train");
            Console.WriteLine("3. Show seats in wagon");
            Console.Write("\nChoose option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Enter train ID: ");
                    var trainId = Console.ReadLine()!;
                    Console.Write("Enter wagon ID: ");
                    var wagonId = Console.ReadLine()!;
                    Console.Write("Number of seats: ");
                    int count = int.Parse(Console.ReadLine()!);

                    _trainService.AddWagon(trainId, wagonId, count);
                    Console.WriteLine("Wagon added successfully.");
                    Console.Write("Please Enter...");
                    Console.ReadLine();
                    break;
                case "2":
                    Console.Write("Enter train ID: ");
                    var tId = Console.ReadLine()!;
                    Console.Write("Enter wagon ID to remove: ");
                    var wId = Console.ReadLine()!;

                    _trainService.RemoveWagon(tId, wId);
                    Console.WriteLine("Wagon removed successfully.");
                    Console.Write("Please Enter...");
                    Console.ReadLine();
                    break;
                case "3":
                    Console.Write("Enter train ID: ");
                    var tr = Console.ReadLine()!;
                    Console.Write("Enter wagon ID: ");
                    var wa = Console.ReadLine()!;

                    var wagon = _trainService.GetWagonById(tr, wa);
                    if (wagon == null) { Console.WriteLine("Wagon not found."); break; }

                    var wvm = wagon.ToPL();
                    foreach (var s in wvm.Seats)
                        Console.WriteLine($"Seat {s.Number}: {s.Status}");
                    Console.Write("Please Enter...");
                    Console.ReadLine();
                    break;
            }
        }

        //Booking Menu
        private void BookingMenu()
        {
            Console.Clear();
            Console.WriteLine("Booking Menu");
            Console.WriteLine("1. Add booking");
            Console.WriteLine("2. Cancel booking");
            Console.WriteLine("3. Update booking");
            Console.WriteLine("4. Show booking info");
            Console.Write("\nChoose option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Enter train ID: ");
                    var t1 = Console.ReadLine()!;
                    Console.Write("Enter wagon ID: ");
                    var w1 = Console.ReadLine()!;
                    Console.Write("Enter seat number: ");
                    int s1 = int.Parse(Console.ReadLine()!);
                    Console.Write("Enter passenger name: ");
                    var p = Console.ReadLine()!;

                    _bookingService.AddBooking(t1, w1, s1, p);
                    Console.WriteLine("Booking added successfully.");
                    Console.Write("Please Enter...");
                    Console.ReadLine();
                    break;
                case "2":
                    Console.Write("Enter booking ID to cancel: ");
                    _bookingService.CancelBooking(Console.ReadLine()!);
                    Console.WriteLine("Booking cancelled successfully.");
                    Console.Write("Please Enter...");
                    Console.ReadLine();
                    break;
                case "3":
                    Console.Write("Enter current booking ID: ");
                    var id3 = Console.ReadLine()!;
                    Console.Write("Enter new train ID: ");
                    var t3 = Console.ReadLine()!;
                    Console.Write("Enter new wagon ID: ");
                    var w3 = Console.ReadLine()!;
                    Console.Write("Enter new seat number: ");
                    int s3 = int.Parse(Console.ReadLine()!);

                    _bookingService.ChangeBooking(id3, t3, w3, s3);
                    Console.WriteLine("Booking updated successfully.");
                    Console.Write("Please Enter...");
                    Console.ReadLine();
                    break;
                case "4":
                    Console.Write("Enter booking ID: ");
                    var b = _bookingService.GetBookingById(Console.ReadLine()!);

                    if (b == null) { Console.WriteLine("Booking not found."); break; }

                    var bvm = b.ToPL();
                    Console.WriteLine($"Booking: {bvm.Id}, Train: {bvm.TrainId}, Wagon: {bvm.WagonId}, " +
                        $"Seat: {bvm.SeatNumber}, Passenger: {bvm.PassengerName}, Date: {bvm.BookingDate}");
                    Console.Write("Please Enter...");
                    Console.ReadLine();
                    break;
            }
        }

        //Search Menu
        private void SearchMenu()
        {
            Console.Clear();
            Console.WriteLine("Search Menu");
            Console.WriteLine("1. Search trains by keyword");
            Console.WriteLine("2. Search bookings by date");
            Console.Write("\nChoose option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Enter the keyword: ");
                    var key = Console.ReadLine()!;

                    foreach (var t in _trainService.SearchTrains(key))
                        Console.WriteLine($"{t.Id}: {t.Name}");
                    Console.Write("Please Enter...");
                    Console.ReadLine();
                    break;
                case "2":
                    Console.Write("Enter Date(yyyy-mm-dd): ");
                    DateTime dt = DateTime.Parse(Console.ReadLine()!);

                    foreach (var b in _bookingService.SearchBookingByDate(dt))
                    {
                        var vm = b.ToPL();
                        Console.WriteLine($"{vm.Id}: {vm.PassengerName} - {vm.BookingDate}");
                    }
                    Console.Write("Please Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
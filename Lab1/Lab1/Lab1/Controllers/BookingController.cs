using Microsoft.AspNetCore.Mvc;

namespace Lab1.Controllers
{
    using Lab1.Domain.AbstractFactory;
    using Lab1.Domain.Bookings;
    using Lab1.Domain.BookingManager;
    using Lab1.Domain.FactoryMethod;
    using Lab1.Domain.Prototype;
    using Lab1.Domain.Rooms;
    using Lab1.Models;
    // Controllers/BookingController.cs
    using Microsoft.AspNetCore.Mvc;

    public class BookingController : Controller
    {
        // GET: /Booking/Create
        [HttpGet]
        public IActionResult Create()
        {
            var vm = new CreateBookingViewModel();
            return View(vm);
        }

        // POST: /Booking/Create
        [HttpPost]
        public IActionResult Create(CreateBookingViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            // 1. Abstract Factory: выбираем комплекс
            IHotelComplexFactory hotelFactory =
                vm.SelectedHotelType == "Business"
                    ? new BusinessHotelFactory()
                    : new ResortHotelFactory();

            // если хочешь, можешь использовать hotelFactory.CreateDefaultRoom()

            // 2. Factory Method: выбираем тип номера
            RoomFactory roomFactory = vm.SelectedRoomType switch
            {
                "Suite" => new SuiteRoomFactory(),
                "Apartment" => new ApartmentRoomFactory(),
                _ => new SingleRoomFactory()
            };
            IRoom room = roomFactory.CreateRoom();

            // 3. Builder: создаём бронь
            var director = new BookingDirector();
            var builder = new BookingBuilder();

            Booking booking = director.CreateBasic(
                builder,
                vm.GuestName,
                room,
                vm.CheckIn,
                vm.CheckOut,
                vm.BreakfastIncluded,
                vm.TransferIncluded
            );

            // 4. Singleton: сохраняем бронь
            BookingManager.Instance.AddBooking(booking);

            // можно редиректить на список
            return RedirectToAction(nameof(List));
        }

        // GET: /Booking/List
        [HttpGet]
        public IActionResult List()
        {
            var bookings = BookingManager.Instance.GetAllBookings();
            return View(bookings);
        }

        // POST: /Booking/CreateGroup – пример Prototype
        [HttpPost]
        public IActionResult CreateGroup(Guid prototypeId)
        {
            var all = BookingManager.Instance.GetAllBookings();
            var prototype = all.FirstOrDefault(b => b.Id == prototypeId);
            if (prototype == null) return NotFound();

            var guests = new[] { "Guest A", "Guest B", "Guest C" };
            var group = GroupBookingService.CreateGroupFromPrototype(prototype, guests);

            foreach (var b in group)
                BookingManager.Instance.AddBooking(b);

            return RedirectToAction(nameof(List));
        }
    }

}

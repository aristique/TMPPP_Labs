using Lab1.Domain.Bookings;
namespace Lab1.Domain.BookingManager
{
    public sealed class BookingManager
    {
        private static readonly Lazy<BookingManager> _instance =
            new Lazy<BookingManager>(() => new BookingManager());

        public static BookingManager Instance => _instance.Value;

        private readonly List<Booking> _bookings = new List<Booking>();

        private BookingManager() { }

        public void AddBooking(Booking booking)
        {
            _bookings.Add(booking);
        }

        public IReadOnlyList<Booking> GetAllBookings() => _bookings.AsReadOnly();
    }
}

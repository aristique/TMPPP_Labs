using Lab1.Domain.Rooms;

namespace Lab1.Domain.Bookings
{
    public class BookingBuilder : IBookingBuilder
    {
        private readonly Booking _booking = new Booking();

        public IBookingBuilder WithGuest(string guestName)
        {
            _booking.GuestName = guestName;
            return this;
        }

        public IBookingBuilder WithRoom(IRoom room)
        {
            _booking.Room = room;
            return this;
        }

        public IBookingBuilder WithDates(DateTime checkIn, DateTime checkOut)
        {
            _booking.CheckIn = checkIn;
            _booking.CheckOut = checkOut;
            return this;
        }

        public IBookingBuilder WithBreakfast()
        {
            _booking.BreakfastIncluded = true;
            return this;
        }

        public IBookingBuilder WithTransfer()
        {
            _booking.TransferIncluded = true;
            return this;
        }

        public Booking Build() => _booking;
    }
}

using Lab1.Domain.Rooms;

namespace Lab1.Domain.Bookings
{
    public interface IBookingBuilder
    {
        IBookingBuilder WithGuest(string guestName);
        IBookingBuilder WithRoom(IRoom room);
        IBookingBuilder WithDates(DateTime checkIn, DateTime checkOut);
        IBookingBuilder WithBreakfast();
        IBookingBuilder WithTransfer();
        Booking Build();
    }
}

using Lab1.Domain.Rooms;

namespace Lab1.Domain.Bookings
{
    public class BookingDirector
    {
        public Booking CreateBasic(IBookingBuilder builder,
            string guest, IRoom room, DateTime checkIn, DateTime checkOut,
            bool breakfast, bool transfer)
        {
            builder.WithGuest(guest)
                   .WithRoom(room)
                   .WithDates(checkIn, checkOut);

            if (breakfast) builder.WithBreakfast();
            if (transfer) builder.WithTransfer();

            return builder.Build();
        }
    }
}

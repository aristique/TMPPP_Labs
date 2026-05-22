using Lab1.Domain.Bookings;

namespace Lab1.Domain.Prototype
{
    public static class GroupBookingService
    {
        public static List<Booking> CreateGroupFromPrototype(
            Booking prototype,
            IEnumerable<string> guestNames)
        {
            var result = new List<Booking>();

            foreach (var name in guestNames)
            {
                var clone = (Booking)prototype.Clone();
                clone.Id = Guid.NewGuid();
                clone.GuestName = name;
                result.Add(clone);
            }

            return result;
        }
    }
}

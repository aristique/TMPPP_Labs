using Lab1.Domain.Rooms;

namespace Lab1.Domain.Bookings
{
    public class Booking : ICloneable
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string GuestName { get; set; } = "";
        public IRoom Room { get; set; } = new SingleRoom();
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public bool BreakfastIncluded { get; set; }
        public bool TransferIncluded { get; set; }

        public object Clone()
        {
            return MemberwiseClone();
        }
    }
}

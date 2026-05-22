using Microsoft.AspNetCore.Mvc;

namespace Lab1.Models
{
    public class CreateBookingViewModel
    {
        public string GuestName { get; set; } = "";
        public string SelectedHotelType { get; set; } = "Business";
        public string SelectedRoomType { get; set; } = "Single";
        public DateTime CheckIn { get; set; } = DateTime.Today.AddDays(1);
        public DateTime CheckOut { get; set; } = DateTime.Today.AddDays(3);
        public bool BreakfastIncluded { get; set; }
        public bool TransferIncluded { get; set; }

        public List<string> HotelTypes { get; } = new() { "Business", "Resort" };
        public List<string> RoomTypes { get; } = new() { "Single", "Suite", "Apartment" };
    }

}

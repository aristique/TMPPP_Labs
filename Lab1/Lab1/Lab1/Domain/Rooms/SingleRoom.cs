namespace Lab1.Domain.Rooms
{
    public class SingleRoom : IRoom
    {
        public string Name => "Single";
        public decimal BasePrice => 50m;
    }
}

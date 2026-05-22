using Lab1.Domain.Rooms;

namespace Lab1.Domain.AbstractFactory
{
    public class ResortHotelFactory : IHotelComplexFactory
    {
        public IRoom CreateDefaultRoom() => new ApartmentRoom();

        public IEnumerable<IHotelFacility> CreateFacilities()
        {
            return new List<IHotelFacility> { new Pool(), new Spa() };
        }
    }

}

using Lab1.Domain.Rooms;

namespace Lab1.Domain.AbstractFactory
{
    public class BusinessHotelFactory : IHotelComplexFactory
    {
        public IRoom CreateDefaultRoom() => new SuiteRoom();

        public IEnumerable<IHotelFacility> CreateFacilities()
        {
            return new List<IHotelFacility> { new Gym() };
        }
    }
}

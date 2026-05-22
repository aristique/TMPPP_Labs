using Lab1.Domain.Rooms;

namespace Lab1.Domain.AbstractFactory
{
    public interface IHotelFacility
    {
        string Description { get; }
    }

    public class Pool : IHotelFacility
    {
        public string Description => "Pool";
    }

    public class Spa : IHotelFacility
    {
        public string Description => "Spa";
    }

    public class Gym : IHotelFacility
    {
        public string Description => "Gym";
    }

    public interface IHotelComplexFactory
    {
        IRoom CreateDefaultRoom();
        IEnumerable<IHotelFacility> CreateFacilities();
    }
}

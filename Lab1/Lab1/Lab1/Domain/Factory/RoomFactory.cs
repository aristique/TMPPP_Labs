using Lab1.Domain.Rooms;

namespace Lab1.Domain.FactoryMethod
{
    public abstract class RoomFactory
    {
        public abstract IRoom CreateRoom();
    }

    public class SingleRoomFactory : RoomFactory
    {
        public override IRoom CreateRoom() => new SingleRoom();
    }

    public class SuiteRoomFactory : RoomFactory
    {
        public override IRoom CreateRoom() => new SuiteRoom();
    }

    public class ApartmentRoomFactory : RoomFactory
    {
        public override IRoom CreateRoom() => new ApartmentRoom();
    }

}

public interface IRoom
{
    void CalculatePrice(int nigts, Room room);
    void CheckIn (string guestName, Room room);
    void CheckOut(Room room);
}
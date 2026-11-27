public class Room:IRoom
{
    public int Id{get; set;}
    public string? RoomNumber{get; set;}
    public int Capacity{get; set;}
    public double PricePerNigth{get; set;}
    bool IsAviable = true;

    public CheckIn(string guestName)
    {
     IsAviable = fasle;
     System.Console.WriteLine("this room is zaynit by "+guestName);
    }
}
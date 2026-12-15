using System.Diagnostics;


// Console.WriteLine("-------------------Testing Grounds------------------------");

//TryParse METHOD

var hotel = new HotelBooking("Hato", DateTime.Today, 4);
Console.WriteLine(hotel.EndDate);
Console.ReadKey();

class HotelBooking
{
    public string GuestName;
    public DateTime StartDate;
    public DateTime EndDate;

    public HotelBooking(string guestName, DateTime startDate, int lengthOfStayInDays)
    {
        GuestName = guestName;
        StartDate = startDate;
        EndDate = startDate.AddDays(lengthOfStayInDays);
    }
}

class Rectangle
{
    private DateTime day;
    public int Width;
    public int Height;
    public Rectangle(int width, int height)
    {
        Width = width;
        Height = height;
    }
}
//
// void getAllProcess()
// {
//     Console.Clear();
//     var processes = Process.GetProcesses();
//     Console.WriteLine("PID - Name - ");
//     foreach (var process in processes)
//     {
//         Console.WriteLine($"{process.Id} - {process.ProcessName}");
//     }
// }

// getAllProcess();

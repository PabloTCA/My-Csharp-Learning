using System.Diagnostics;


// Console.WriteLine("-------------------Testing Grounds------------------------");

//TryParse METHOD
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


var rectangle1 = new Rectangle(2,3);
var calculator = new ShapesMeasurementCalculator();
Console.WriteLine(rectangle1.Height);
Console.WriteLine(rectangle1.CalculateArea());
Console.WriteLine(rectangle1.CalculateCircumference());
Console.WriteLine(calculator.CalculateRectangleArea(rectangle1));
Console.WriteLine(calculator.CalculateRectangleCircumference(rectangle1));

var hotel = new HotelBooking("Hato", DateTime.Today, 4);
Console.WriteLine(hotel.EndDate);
Console.ReadKey();

var medicalAppointment = new MedicalAppointment("John Smith", new DateTime(2023,4,4));
medicalAppointment.Reschedule(new DateTime(2023,4,5));
public class Dog
{
    private string _name;
    private string _breed;
    private int _weight;
        
    public Dog(string name, string breed, int weight)
    {
        _name = name;
        _breed = breed;
        _weight = weight;
    }
    public Dog(string name, int weight) : this(name, "mixed-breed", weight)
    {
    }
    public string Describe()
    {
        return
            $"This dog is named {_name}, it's a {_breed}, and it weighs {_weight} kilograms, so it's a {DescribeSize()} dog.";
    }

    private string DescribeSize()
    {
        return _weight switch
        {
            < 5 => "tiny",
            < 30 => "medium",
            _ => "large"
        };
    }
}
class MedicalAppointmentPrinter
{
    public void Print(MedicalAppointment medicalAppointment)
    {
        Console.WriteLine("Appointment will take on" + medicalAppointment.GetDate());
    }
}

//Method Overloading

class MedicalAppointment
{
    private string _patientName;
    private DateTime _date;
    public MedicalAppointment(string patientName, DateTime date)
    {
        _patientName = patientName;
        _date = date;
    }
    //Overloading Constructors
    public MedicalAppointment(string patientName, int daysFromNow = 7) // adding a value makes it optional
    {
        _patientName = patientName;
        _date = DateTime.Now.AddDays(daysFromNow);
    }
    
    //We can call the constructor from above instead of repeating the code again.
    // public MedicalAppointment(string patientName) : this(patientName, 7)
    // {
    // }
    
    public DateTime GetDate() => _date;
    
    //Method overloading below:
    public void Reschedule(DateTime date)
    {
        _date = date;
        var printer = new MedicalAppointmentPrinter();
        printer.Print(this);
    }
    //Creating other method with different parameters and same name is method overloading.
    public void OverwriteMonthAndDay(int month, int day)
    {
        _date = new DateTime(_date.Year, month, day);
    }

    public void MoveByMonthsAndDays(int monthsToAdd, int daysToAdd)
    {
        _date = new DateTime(
            _date.Year,
            _date.Month + monthsToAdd,
            _date.Day + daysToAdd
        );
    }
}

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
    public int Width;
    public int Height;
    public Rectangle(int width, int height)
    {
        Width = GetLengthOrDefault(width, nameof(Width));
        Height = GetLengthOrDefault(height, nameof(Height));
    }

    private int GetLengthOrDefault(int length, string name)
    {
        int defaultValueIfNonPositive = 1;
        if (length <= 0)
        {
            Console.WriteLine($"{name} must be positive number");
            return defaultValueIfNonPositive;
        }
        return length;
    }

    public int CalculateCircumference()
    {
        return 2 * Width + 2 * Height;
    }
    // Expression body method:
    public int CalculateArea() => Width * Height;
}

class ShapesMeasurementCalculator
{
    public int CalculateRectangleCircumference(Rectangle rectangle)
    {
        return 2 * rectangle.Width + 2 * rectangle.Height;
    }

    public int CalculateRectangleArea(Rectangle rectangle)
    {
        return rectangle.Width * rectangle.Height;
    }
}



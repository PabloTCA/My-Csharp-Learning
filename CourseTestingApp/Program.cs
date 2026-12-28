using System.Diagnostics;


// Console.WriteLine("-------------------Testing Grounds------------------------");

var numbers = new List<int> { 1, 4, 6, -1, 12, 44, -8, -19 };
bool shallAddPositiveOnly = true;
NumbersSumCalculator calculator =
    shallAddPositiveOnly ? new PositiveNumbersSumCalculator() : new NumbersSumCalculator();

int sum = calculator.Calculate(numbers);

Console.WriteLine("Sum is: " + sum);

// using CourseTestingApp.ObjectOrientedProgramming;
//
// var pizza = new Inheritance.Pizza();
//
// pizza.AddIngredient(new Inheritance.Cheddar());
// pizza.AddIngredient(new Inheritance.Mozzarella());
// pizza.AddIngredient(new Inheritance.TomatoSauce());
//
// Console.WriteLine(pizza.Describe());
//
// var ingredients = new List<Inheritance.Ingredient>
// {
//     new Inheritance.Cheddar(),
//     new Inheritance.Mozzarella(),
//     new Inheritance.TomatoSauce()
// };
//
// foreach (var ingredient in ingredients)
// {
//     Console.WriteLine(ingredient.Name);
// }

Console.ReadKey();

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
//
//
// var rectangle1 = new Rectangle(2,3);
// var calculator = new ShapesMeasurementCalculator();
// Console.WriteLine(rectangle1.GetHeight());
// Console.WriteLine(rectangle1.Width);
// Console.WriteLine(rectangle1.CalculateArea());
// Console.WriteLine(rectangle1.CalculateCircumference());
// Console.WriteLine(calculator.CalculateRectangleArea(rectangle1));
// Console.WriteLine(calculator.CalculateRectangleCircumference(rectangle1));
//
// // Using the width property
// // rectangle1.Width = 30; only when the set is public
//
// var hotel = new HotelBooking("Hato", DateTime.Today, 4);
// Console.WriteLine(hotel.EndDate);
// Console.ReadKey();
//
// var medicalAppointment = new MedicalAppointment("John Smith", new DateTime(2023,4,4));
// medicalAppointment.Reschedule(new DateTime(2023,4,5));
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
    private const int NumberOfSides = 4;
    // By setting the fields as readonly this makes them impossible to modify them after they are assign in the constructor
    // public readonly int Width;
    // public readonly int Height;
    
    // If we want to create a private for writing but public for reading:
    private int _width;
    private int _height;
    
    //Special method for reading those private fields:
    public int GetHeight() => _height;
    public void SetHeight(int value)
    {
        if (value > 0)
        {
            _height = value;
        }
    }
    //Same methods but they are included in C#
    // Also this is the old way to call them:
    // public int Width
    // {
    //     get
    //     {
    //         return _width;
    //     }
    //     private set
    //     {
    //         if (value < 10)
    //         {
    //             _width = value;
    //         }
    //     }
    // }
    // but let's use the newer way
    public int Width { get; private set; }


    public Rectangle(int width, int height)
    {
        // There is no problem to assign a value here because this is the constructor
        _width = GetLengthOrDefault(width, nameof(_width));
        _height = GetLengthOrDefault(height, nameof(_height));
    }

    private int GetLengthOrDefault(int length, string name)
    {
        const int defaultValueIfNonPositive = 1;
        if (length <= 0)
        {
            Console.WriteLine($"{name} must be positive number");
            return defaultValueIfNonPositive;
        }
        return length;
    }

    public int CalculateCircumference()
    {
        return 2 * _width + 2 * _height;
    }
    // Expression body method:
    public int CalculateArea() => _width * _height;
}

class ShapesMeasurementCalculator
{
    public int CalculateRectangleCircumference(Rectangle rectangle)
    {
        return 2 * rectangle.Width + 2 * rectangle.GetHeight();
    }

    public int CalculateRectangleArea(Rectangle rectangle)
    {
        return rectangle.Width * rectangle.GetHeight();
    }
}

public class Order
{
    // private string _item;
    private DateTime _date;

    public string Item { get; }
    public DateTime Date
    {
        get;
        set
        {
            field = value;
            if(value.Year == DateTime.Now.Year)
            {
                _date = value;
            }
        }
    }
    public Order(string item, DateTime date)
    {
        Item = item;
        Date = date;
    }
}

public static class Calculator
{
    public static int Add(int a, int b) => a + b;
    public static int Subtract(int a, int b) => a - b;
    public static int Multiply(int a, int b) => a * b;
}
// Exercise
public static class NumberToDayOfWeekTranslator
{
    public static string Translate(int day) => day switch
    {
        1 => "Monday",
        2 => "Tuesday",
        3 => "Wednesday",
        4 => "Thursday",
        5 => "Friday",
        6 => "Saturday",
        7 => "Sunday",
        _ => "Invalid day of the week"
    };
}

//Another Exercise
public static class StringsTransformer
{
    public static string TransformSeparators(string input, string originalSeparator, string targetSeparator)
    {
        var result = input.Split(originalSeparator);
        return string.Join(targetSeparator, result);
    }
}

public class NumbersSumCalculator
{
    public int Calculate(List<int> numbers)
    {
        int sum = 0;
        foreach (var number in numbers)
        {
            if (ShallBeAdded(number))
            {
                sum += number;
            }
        }
        return sum;
    }

    protected virtual bool ShallBeAdded(int number)
    {
        return true;
    }
}
public class PositiveNumbersSumCalculator : NumbersSumCalculator
{
    protected override bool ShallBeAdded(int number)
    {
        return number > 0;
    }
}

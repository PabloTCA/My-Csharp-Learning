using System.Diagnostics;


// Console.WriteLine("-------------------Testing Grounds------------------------");

void arrayMethod()
{
    char[,] letter = new char[2, 3];
    letter[0, 0] = 'A';
    letter[0, 1] = 'B';
    letter[0, 2] = 'C';
    letter[1, 0] = 'D';
    letter[1, 1] = 'E';
    letter[1, 2] = 'F';

    var height = letter.GetLength(0);
    var width = letter.GetLength(1);


    for (int i = 0; i < height; i++)
    {
        for (int j = 0; j < width; j++)
        {
            Console.WriteLine($"Element is {letter[i,j]}");
        }
    }
    
}

arrayMethod();

void getAllProcess()
{
    Console.Clear();
    var processes = Process.GetProcesses();
    Console.WriteLine("PID - Name - ");
    foreach (var process in processes)
    {
        Console.WriteLine($"{process.Id} - {process.ProcessName}");
    }
}

// getAllProcess();


char ConvertPointsToGrade(int points)
{
    return points switch
    {
        >= 90 => 'A',
        >= 80 => 'B',
        >= 50 => 'C',
        _ => 'D'
    };
}

static int CalculateSumOfNumbersBetween(int firstNumber, int lastNumber)
{
    int sum = 0;
    while (firstNumber <= lastNumber)
    {
        sum += firstNumber;
        firstNumber++;
    }

    return sum;
}

static string RepeatCharacter(char character, int targetLenght)
{
    int stringLenght = 0;
    string stringToReturn = "";
    do
    {
        stringToReturn += character;
        stringLenght++;
    } while (stringLenght < targetLenght);

    return stringToReturn;
}

// Console.WriteLine(ConvertPointsToGrade(4));
Console.WriteLine(RepeatCharacter('c', 4));

// Console.WriteLine();
using System.Diagnostics;


// Console.WriteLine("-------------------Testing Grounds------------------------");

//TryParse METHOD
Console.WriteLine("Enter a Number: ");
var userInput = Console.ReadLine();

bool isParsingSuccessful = int.TryParse(userInput, out int number);

Console.WriteLine(isParsingSuccessful);
Console.WriteLine(number);



var numbers = new[] { 10, -8, 3, -2, 9 };
int nonPositiveCount;
var onlyPositive = GetOnlyPositive(numbers, out nonPositiveCount);
Console.WriteLine(nonPositiveCount);

List<int> GetOnlyPositive(int[] numbers, out int countOfNonPositive)
{
    countOfNonPositive = 0;
    var result = new List<int>();
    foreach (int number in numbers)
    {
        if (number > 0) result.Add(number);
        else countOfNonPositive++;
    }
    
    return result;
}




static List<string> OnlyUpperCaseWords(List<string> words)
{
    List<string> upperCaseWords = new List<string>();
    foreach (var word in words)
    {
        if ((!word.Any(char.IsDigit) || !word.Any(char.IsSymbol)) && word == word.ToUpper())
        {
            if(!upperCaseWords.Contains(word))
            {
                upperCaseWords.Add(word);
            }
        }
    }

    return upperCaseWords;
}
// Other way to solve this example is:
bool IsUpperCase(string word)
{
    var isUpperCase = true;
    foreach (var letter in word)
    {
        if (!char.IsUpper(letter)) isUpperCase = false;
    }
    return isUpperCase;
}

List<string> VarOnlyUpperCaseWords(List<string> words)
{
    var result = new List<string>();
    foreach (var word in words)
    {
        if (result.Contains(word))
        {
            continue;
        }
        bool isWordUpperCase = IsUpperCase(word);
        if (isWordUpperCase)
        {
            result.Add(word);
        }
    }
    return result;
}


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
return;

static void ListTesting()
{
    List<string> words = new List<string>()
    {
        "First Word",
        "Second Word",
        "Third Word"
    };
    Console.WriteLine("Count of element is: " + words.Count);
    // words.Add("First Word");
    Console.WriteLine("Count of element is: " + words.Count);
    // words.Add("Second Word");
    Console.WriteLine("Count of element is: " + words.Count);
    // words.Add("Third Word");
    foreach (var word in words)
    {
        Console.WriteLine(word);
    }
}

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


// Console.WriteLine();
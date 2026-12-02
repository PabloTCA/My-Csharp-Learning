

Console.WriteLine("Welcome to the Console Calculator");

bool calculatorRunning = true;

while (calculatorRunning)
{
    Console.WriteLine("Select a operation:");
    Console.WriteLine("[1] for add operation (+)");
    Console.WriteLine("[2] for subtract operation (-)");
    Console.WriteLine("[3] for multiply operation (x)");
    Console.WriteLine("[4] for division operation (/)");

    var userSelection = Console.ReadLine()?.ToUpperInvariant();
    
    Console.WriteLine("Input the first number");
    float firstNumber = float.Parse(Console.ReadLine() ?? "0");
    
    Console.WriteLine("Input the second number");
    float secondNumber = float.Parse(Console.ReadLine() ?? "0");

    
    switch (userSelection)
    {
        case "1":
            Console.WriteLine($"Result\n{firstNumber} + {secondNumber} = {firstNumber+secondNumber}");
            break;
        case "2":
            Console.WriteLine($"Result\n{firstNumber} - {secondNumber} = {firstNumber-secondNumber}");
            break;
        case "3":
            Console.WriteLine($"Result\n{firstNumber} x {secondNumber} = {firstNumber*secondNumber}");
            break;
        case "4":
            Console.WriteLine(secondNumber == 0
                ? "Cannot divide by 0"
                : $"Result\n{firstNumber} / {secondNumber} = {firstNumber / secondNumber}");
            break;
        case "E":
            calculatorRunning = false;
            break;
        default:
            Console.WriteLine("Wrong input... Please select 1, 2, 3, 4 or E");
            break;
    }

}
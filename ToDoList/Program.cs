//Declaring the to do list (a list of strings)
var toDoList = new List<string?>();
var stillRunning = true;

Console.WriteLine("Hello");
while (stillRunning)
{
    // APP Menu
    Console.WriteLine("What do you want to do?");
    Console.WriteLine("[S] See all todos");
    Console.WriteLine("[A] Add a todo");
    Console.WriteLine("[R] Remove a todo");
    Console.WriteLine("[E] Exit");
    
    // Handle a user Input
    var choice = Console.ReadLine();

    switch (choice?.ToUpperInvariant())
    {
        case "S":
            PrintToDoList();
            break;
        case "A":
            PrintToDoList();
            PrintSelectedOption("Add a to do");
            AddTodo();
            Console.WriteLine("TODO Successfully added");
            break;
        case "R":
            PrintSelectedOption("Remove a task");
            PrintToDoList();
            RemoveATodo();
            break;
        case "E":
            PrintSelectedOption("Exit");
            stillRunning = false;
            break;
        default:
            Console.WriteLine("Invalid input, please select a valid option\n");
            break;
    }
}

return;

void PrintToDoList(){
    if(toDoList.Count > 0)
    {
        PrintSelectedOption("See all todos");
        foreach (var todo in toDoList)
        {
            Console.WriteLine($"{toDoList.IndexOf(todo) + 1} - {todo}");
        }
    }
    else Console.WriteLine("NO TODOs have benn added yet");
}

void RemoveATodo()
{
    if (toDoList.Count <= 0) return;
    var userInputLoop = true;
    while (userInputLoop)
    {
        Console.WriteLine("Enter the number of the task you want to remove");
        var userInput = Console.ReadLine();
        if (userInput?.Trim().Length == 0)
        {
            Console.WriteLine("Selected index cannot be empty.");
            Console.WriteLine("Enter the number of the task you want to remove");
        }
        else
        {
            var successfulParse = int.TryParse(userInput, out var number);
            if (!successfulParse)
            {
                Console.WriteLine("Invalid option, please enter a valid number.");
            }
            else
            {
                if(toDoList.Contains(userInput))
                {
                    toDoList.RemoveAt(number - 1);
                    userInputLoop = false;
                }
                else
                {
                    Console.WriteLine("The given index is not valid");
                    PrintToDoList();
                }
            }
        }
    }
}

void AddTodo()
{
    var userInput = StringVerification();
    var validTodo = !toDoList.Contains(userInput);
    while (!validTodo)
    {
        Console.WriteLine("The description must be unique.");
        userInput = StringVerification();
        validTodo = !toDoList.Contains(userInput);
    }
    toDoList.Add(userInput);
}
string? StringVerification()
{
    Console.WriteLine("Please add a TODO");
    var userInput = Console.ReadLine();
    var validString = userInput?.Trim() != string.Empty;
    while (!validString) 
    {
        Console.WriteLine("The description cannot be empty");
        Console.WriteLine("Please Enter the TODO description:");
        userInput = Console.ReadLine();
        validString = userInput?.Trim() != string.Empty;
    }
    return userInput;
}
void PrintSelectedOption(string optionSelected)
{
    Console.WriteLine("\nSelected option: " + optionSelected + "\n");
}
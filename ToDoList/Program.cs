

//Declaring the to do list (a list of strings)
var toDoList = new List<string?>();
Console.WriteLine("Hello");

bool stillRunning = true;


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
    // Console.WriteLine(choice);

    switch (choice.ToUpper())
    {
        case "S":
            PrintSelectedOption("See all todos");
            foreach (var toDo in toDoList)
            {
                Console.WriteLine($"{toDoList.IndexOf(toDo) + 1} - {toDo}");
            }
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
            if (toDoList.Count > 0)
            {
                Console.WriteLine("Enter the number of the task you want to remove");
                var userInput = Console.ReadLine();
                bool successfulParse = int.TryParse(userInput, out var number);
                while (!successfulParse && userInput?.Trim().Length > 0)
                {
                    if(!(userInput?.Trim().Length > 0))
                    {
                        Console.WriteLine("Selected index cannot be empty.");
                        Console.WriteLine("Enter the number of the task you want to remove");
                    }

                    if (!successfulParse)
                    {
                        Console.WriteLine("Invalid option, please enter a valid number.");
                        userInput = Console.ReadLine();
                        successfulParse = int.TryParse(userInput, out number);
                    }
                }
                toDoList.RemoveAt(number - 1);
            }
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
    if(toDoList.Count > 0) PrintSelectedOption("See all todos");
    else Console.WriteLine("NO TODOs have benn added yet");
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
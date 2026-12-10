

//Declaring the to do list (a list of strings)
var toDoList = new List<string>();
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
            if(toDoList.Count > 0) PrintSelectedOption("See all todos");
            else Console.WriteLine("NO TODOs have been added yet.");
            PrintSelectedOption("Add a to do");
            var newItem = Console.ReadLine();
            if (newItem == "")
            {
                
            }
            else if (toDoList.Contains(newItem))
            {
                Console.WriteLine();
            }
            toDoList.Add(newItem);
            break;
        case "R":
            PrintSelectedOption("Remove a task");
            Console.WriteLine("Enter the number of the task you want to remove");
            var userInput = Console.ReadLine();
            var value = int.Parse(userInput) - 1;
            toDoList.RemoveAt(value);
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
void PrintSelectedOption(string optionSelected)
{
    Console.WriteLine("\nSelected option: " + optionSelected + "\n");
}
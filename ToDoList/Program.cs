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
            PrintSelectedOption("Add a to do");
            var newItem = Console.ReadLine();
            if (newItem != "")
            {
                toDoList.Add(newItem);
            }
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
    }
}
void PrintSelectedOption(string optionSelected)
{
    Console.WriteLine("\nSelected option: " + optionSelected + "\n");
}
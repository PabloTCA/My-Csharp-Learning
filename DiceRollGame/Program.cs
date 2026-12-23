
var guestRemaining = 3;
var win = false;
var rand = new Random();
var rolledNumber = rand.Next(1,6);

Console.WriteLine(rolledNumber);
Console.WriteLine("Dice rolled. Guess the number it shows in 3 tries!. Good Luck!");

while (guestRemaining > 0 || win)
{
    var validInput = int.TryParse(Console.ReadLine(), out var userGuess);
    if (userGuess == rolledNumber) win = false;
    else guestRemaining--;
}


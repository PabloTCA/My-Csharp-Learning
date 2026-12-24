// using DiceRollGame;
// var guestRemaining = 3;
// var win = false;
// var rand = new Random();
// var rolledNumber = rand.Next(1,7);
//
// // Console.WriteLine(rolledNumber);
// Console.WriteLine("Dice rolled. Guess the number it shows in 3 tries!. Good Luck!");
//
// while (guestRemaining > 0 && !win)
// {
//     var userInput = Console.ReadLine();
//     if (Validator.isValid(userInput, out var result))
//     {
//         if (UserInput.InputResult(result, rolledNumber))
//         {
//             Console.WriteLine("You Win");
//             win = true;
//         }
//         else
//         {
//             guestRemaining--;
//             Console.WriteLine(Opportunities.AnotherChance(guestRemaining));
//         }
//     }
//     else
//     {
//         Console.WriteLine("Incorrect Input");
//     }
//     
// }
var random = new Random();
var dice = new Dice(random);
var guessingGame = new GuessingGame(dice);

bool gameResult = guessingGame.Play();
Console.WriteLine(gameResult);
class GuessingGame
{
    private readonly Dice _dice;
    private const int InitialTries = 3;
    public GuessingGame(Dice dice)
    {
        _dice = dice;
    }

    public bool Play()
    {
        var diceRollResult = _dice.Roll();
        Console.WriteLine($"Dice rolled. Guess what number it shows in {InitialTries} tries.");
        var triesLeft = InitialTries;
        while (triesLeft > 0)
        {
            var guess = ConsoleReader.ReadInteger("Enter a number: ");
            if (guess == diceRollResult)
            {
                return true;
            }
            Console.WriteLine("Wrong number");
            --triesLeft;
        }
        return false;
    }
}

public static class ConsoleReader
{
    public static int ReadInteger(string message)
    {
        int result;
        do
        {
            Console.WriteLine(message);
        } while (!int.TryParse(Console.ReadLine(), out result));
        return result;
    }
}



public class Dice
{
    private readonly Random _random;
    private const int SidesCount = 6;
    public Dice(Random random)
    {
        _random = random;
    }
    public int Roll() => _random.Next(1, SidesCount + 1);
    public void Describe() => Console.WriteLine($"This is a dice with {SidesCount} sides.");
}


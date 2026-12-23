namespace DiceRollGame;

public class ReadConsole
{
    public static bool isValidNumber(string? userInput)
    {
        return int.TryParse(userInput, out var result);
    }
}
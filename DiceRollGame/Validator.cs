namespace DiceRollGame;

public static class Validator
{
    public static bool isValid(string userInput, out int result)
    {
        return int.TryParse(userInput, out result);
    }
}
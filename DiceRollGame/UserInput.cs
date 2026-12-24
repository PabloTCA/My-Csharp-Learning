namespace DiceRollGame;

public static class UserInput
{
    public static bool InputResult(int userGuess, int diceNumber)
    {
        return userGuess == diceNumber;
    }
}
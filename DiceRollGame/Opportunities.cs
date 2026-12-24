namespace DiceRollGame;

static class Opportunities
{
    public static string AnotherChance(int remainingOpp)
    {
        return remainingOpp > 0 ? "Wrong number" : "Wrong number.\nYou lose";
    }
}
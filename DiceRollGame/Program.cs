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

using DiceRollGame.Game;
var random = new Random();
var dice = new Dice(random);
var guessingGame = new GuessingGame(dice);

GameResult gameResult = guessingGame.Play();
GuessingGame.PrintResult(gameResult);


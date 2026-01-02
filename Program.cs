
Random random = new Random();

int numberToGuess = random.Next(1, 101);
int guessNumber = 0;
Console.WriteLine(numberToGuess);

try
{
    do
    {
        Console.Write("\nEnter your first guess: ");
        string userGuess = Console.ReadLine();
        guessNumber = int.Parse(userGuess);

        if (guessNumber > numberToGuess)
        {
            Console.Write("Too high. Try again.");
        }
        else if (guessNumber < numberToGuess)
        {
            Console.Write("Too low. Try again.");
        }
    } while (guessNumber != numberToGuess);

    Console.Write("Great job!");

}
catch (Exception ex)
{
    Console.WriteLine("Error:" + ex.Message);
    Console.WriteLine("Since you didn't give me a number, the game is over.  You Lose!");

}

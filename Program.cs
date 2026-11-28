namespace guessNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string? answer = null;
            do
            {
                replay();
                Console.WriteLine("do you wanna play again yes or no??");
                answer = Console.ReadLine();

            }
            while (answer == "yes");
            if (answer == "no")
            {
                Console.WriteLine("Thanks for playing! I hope to see you again.");
            }
        }


        static void replay()
        {
            Console.Write("wlcome again to my play!!");
            Console.WriteLine("lets go play again. can you find the numer in 10 steps??");

            Random num = new Random();
            int winnum = num.Next(0, 101);
            int guessednum = 0;
            int guess = 0;
            int leftguesses = 0;

            while ((guess != winnum) && (guessednum < 10))
            {
                guessednum++;
                Console.Write("enter your guess=");
         
                while (!int.TryParse(Console.ReadLine(), out guess)) 
                {
                    Console.WriteLine("pls enter a number dear!");
                    Console.Write("enter your guess=");
                }
                while(guess < 1 || guess > 100)
                {
                    Console.WriteLine("error!!!Please enter a number between 1 and 100.");
                    Console.Write("enter your guess=");
                    int.TryParse(Console.ReadLine(),out guess);

                }
                leftguesses = guessednum - 10;
                Console.WriteLine("---------------------------------------------");
                if ((guess > winnum) && (guessednum < 10))
                {
                    Console.WriteLine("your guess is too high! guess low number");
                    Console.Write("you have");
                }
                else if ((guess < winnum) && (guessednum < 10))
                {
                    Console.WriteLine("your guess is too low! guess high number");
                }
            }
            if (guess == winnum)
            {
                Console.WriteLine("you win!!!!");
                Console.WriteLine("you guess in " + guessednum + " step perfect!!!");
            }
            else
            { Console.WriteLine("you cant find in 10 steps. you lose!!!");
                Console.Write("the number was = " + winnum);
            }
        }


    }
}

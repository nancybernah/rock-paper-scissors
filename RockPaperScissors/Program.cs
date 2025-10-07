public class Program
{
    const int Rock = 0;
    const int Paper = 1;
    const int Scissor = 2;
    const int Spock = 3;
    const int Lizard = 4;
    const int ComputerWin = 1;
    const int computerLose = -1;
    const int Draw = 0;
    public static void Main(string[] arg)
    {
        int wins = 0;
        int losses = 0;
        int draws = 0;
        while (true) 
        {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("Choose [r]ock, [p]aper, [s]cissors, spoc[K], [L]izzard or [q]uit:");
        Console.ResetColor();
        var input = Console.ReadKey(true);
        int userGesture = -1;
        if (input.Key == ConsoleKey.Q)
        {
            break;
        }
        else if (input.Key == ConsoleKey.R)
        {
            userGesture = Rock; 
        }
        else if (input.Key == ConsoleKey.P)
        {
            userGesture = Paper;
        }
        else if (input.Key == ConsoleKey.S)
        {
            userGesture = Scissor;
        }
        else if (input.Key == ConsoleKey.K)
        {
            userGesture = Spock;
        }
        else if (input.Key == ConsoleKey.L)
        {
            userGesture = Lizard;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid entry, choose [r]ock, [p]aper, [s]cissors, or [q]uit:");
            Console.ResetColor();
        }
        Console.ForegroundColor = ConsoleColor.Green;
        switch (userGesture)
        {
            case Rock:
            Console.WriteLine("You chose rock");
            break;
            case Paper:
            Console.WriteLine("You chose paper");
            break;
            case Scissor:
            Console.WriteLine("You chose scissor");
            break;
            case Spock:
            Console.WriteLine("You chose spock");
            break;
            case Lizard:
            Console.WriteLine("You chose lizard");
            break;
        }
        Console.ResetColor();
        var seed = (int)DateTime.Now.Ticks;
        var rand = new Random(seed);

        var computerGesture = rand.Next(Rock,  Scissor+3);
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        switch (computerGesture)
        {
            case Rock:
            Console.WriteLine("Computer chose rock");
            break;
            case Paper:
            Console.WriteLine("Computer chose paper");
            break;
            case Scissor:
            Console.WriteLine("Computer chose scissor");
            break;
             case Spock:
            Console.WriteLine("Computer chose spock");
            break;
            case Lizard:
            Console.WriteLine("Computer chose lizard");
            break;
        }
        Console.ResetColor();
        int outcome = 0;
        if (userGesture == Rock)
        {
            if (computerGesture == Rock)
            {
                outcome = Draw;
            }
            else if (computerGesture == Scissor)
            {
                outcome = computerLose;
            }
            else if (computerGesture == Spock)
            {
                outcome = ComputerWin;
            }
            else if (computerGesture == Lizard)
            {
                outcome = computerLose;
            }
            else
            {
                outcome = ComputerWin;
            }
        }
        else if (userGesture == Paper)
        {
            if (computerGesture == Rock)
            {
                outcome = computerLose;
            }
            else if (computerGesture == Scissor)
            {
                outcome = ComputerWin;
            }
            else if (computerGesture == Spock)
            {
                outcome = computerLose;
            }
            else if (computerGesture == Lizard)
            {
                outcome = ComputerWin;
            }
            else
            {
                outcome = Draw;
            }
        }
        else if (userGesture == Scissor)
        {
            if (computerGesture == Rock)
            {
                outcome = ComputerWin;
            }
            else if (computerGesture == Scissor)
            {
                outcome = Draw;
            }
            else if (computerGesture == Spock)
            {
                outcome = ComputerWin;
            }
            else if (computerGesture == Lizard)
            {
                outcome = computerLose;
            }
            else
            {
                outcome = ComputerWin;
            }
        }
        if (outcome == ComputerWin)
        {
            losses ++;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("You lose");
            Console.ResetColor();
        }
        else if (outcome == computerLose)
        {
            wins++;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("You Win!");
            Console.ResetColor();
        }
        else if (outcome == Draw)
        {
            draws++;
            Console.WriteLine("It's a draw");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid input");
            Console.ResetColor();
        }
        Console.WriteLine($"you have {wins} wins, {draws} draws and {losses} losses");
        }
    }
}

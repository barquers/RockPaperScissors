Console.Title = "RockPaperScissors";

int playerScore;
int enemyScore;
int playerThrow; //1 = rock, 2 = paper, 3 = scissors
int enemyThrow;
int gamesWon;
string? playerName;
string? playerThrowString;
string enemyThrowString;
Random random = new Random();
bool validTurn = false;
bool restart;
bool newPlayer = true;

static void Wait(int milliseconds = 0)
{ 
    Thread.Sleep(milliseconds);
}

Console.Clear();

while (newPlayer)
{
    Console.Clear();
    gamesWon = 0;
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Welcome to Rock, Paper, Scissors!");
    Console.WriteLine("Please input player name:");
    playerName = Console.ReadLine();
    Console.Clear();
    
    Console.WriteLine("Rules are best of 3. Tie throws are thrown again.");
    Wait(3000);
    Console.Clear();

    restart = true;

    while (restart)
    {
        playerScore = 0;
        enemyScore = 0;
        playerThrow = 0;
        enemyThrow = 0;

        for (int roundNumber = 1; playerScore < 3 && enemyScore < 3; roundNumber++)
        {
            Console.Clear();
            
            if (gamesWon >= 1)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Games won: {gamesWon}");
            }
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Round: {roundNumber}");


            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"{playerName}'s score: {playerScore}");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($" Enemy's score: {enemyScore}");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nPress 'R' for rock, 'P' for paper, or 'S' for scissors");

            playerThrowString = Console.ReadLine();

            switch (playerThrowString)
            {
                case "r":
                    playerThrow = 1;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"{playerName}: Rock");
                    validTurn = true;
                    break;
                case "p":
                    playerThrow = 2;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"{playerName}: Paper");
                    validTurn = true;
                    break;
                case "s":
                    playerThrow = 3;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"{playerName}: Scissors");
                    validTurn = true;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("That doesn't look like an option . . .");
                    Wait(2000);
                    roundNumber--;
                    Console.Clear();
                    break;
            }

            if (validTurn)
            {
                enemyThrow = random.Next(1, 4);
                switch (enemyThrow)
                {
                    case 1:
                        enemyThrowString = "Rock";
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($" Enemy: {enemyThrowString}");
                        break;
                    case 2:
                        enemyThrowString = "Paper";
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($" Enemy: {enemyThrowString}");
                        break;
                    case 3:
                        enemyThrowString = "Scissors";
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($" Enemy: {enemyThrowString}");
                        break;
                }
            }

            if (playerThrow == 1 && enemyThrow == 2 ||
                playerThrow == 2 && enemyThrow == 3 ||
                playerThrow == 3 && enemyThrow == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You lose this round!");
                enemyScore++;
                Wait(1800);
                Console.Clear();
            }
            else if (playerThrow == 1 && enemyThrow == 3 ||
                     playerThrow == 2 && enemyThrow == 1 ||
                     playerThrow == 3 && enemyThrow == 2)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("You win this round!");
                playerScore++;
                Wait(1800);
                Console.Clear();
            }
            else if (playerThrow == enemyThrow && validTurn)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("It's a tie round! Throw again!");
                roundNumber--;
                Wait(1800);
                Console.Clear();
            }
        }

        if (playerScore > enemyScore)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Congratulations {playerName}! You win!");
            gamesWon++;
            Wait(800);
            Console.WriteLine($"Final score: {playerScore} to {enemyScore}");
            Wait(2500);
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Better luck next time, {playerName}!");
            Wait(800);
            Console.WriteLine($"Final score: {enemyScore} to {playerScore}");
            Wait(2500);
        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.WriteLine($"Press 'Q' to play again as {playerName}");
        Wait(300);
        Console.WriteLine("Press 'N' for new player");
        Wait(300);
        Console.WriteLine("Press any other key to exit . . .");

        ConsoleKey key;
        do
        {
            key = Console.ReadKey(true).Key;
        }  while (key is not (ConsoleKey.Q or ConsoleKey.N));
        
        restart = key == ConsoleKey.Q;
        newPlayer = key == ConsoleKey.N;

    }

}

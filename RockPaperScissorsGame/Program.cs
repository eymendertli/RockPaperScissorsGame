// See https://aka.ms/new-console-template for more information

// See https://aka.ms/new-console-template for more information

Console.WriteLine("Hello, Welcome to Rock Paper Scissors Game!");
Console.WriteLine();

Random random = new Random();

char answer;
do
{
    int userScore = 0;
    int computerScore = 0;
    
    do
    {
        int randomChoice = random.Next(1, 4);

        string? userChoice;
        string computerChoice;

        switch (randomChoice)
        {
            case 1:
                computerChoice = "rock";
                break;

            case 2:
                computerChoice = "paper";
                break;

            case 3:
                computerChoice = "scissors";
                break;

            default: return;
        }


        while (true)
        {
            Console.Write("Please enter your choice (rock, paper, scissors): ");
            userChoice = Console.ReadLine()?.ToLower() ?? "";

            if (userChoice == "rock" || userChoice == "paper" || userChoice == "scissors")
                break;

            Console.WriteLine("Invalid choice! Please try again.\n");
        }


        if (computerChoice == "rock")
        {
            if (userChoice == "paper")
            {
                Console.WriteLine("Your choice is Paper!");
                Console.WriteLine("Computer choice is Rock!");
                Console.WriteLine("You Win!");
                userScore++;
                Console.WriteLine("Your score: " + userScore);
                Console.WriteLine("Computer score: " + computerScore);
            }
            else if (userChoice == "scissors")
            {
                Console.WriteLine("Your choice is Scissors!");
                Console.WriteLine("Computer choice is Rock!");
                Console.WriteLine("You Lose!");
                computerScore++;
                Console.WriteLine("Your score: " + userScore);
                Console.WriteLine("Computer score: " + computerScore);
            }
            else
            {
                Console.WriteLine("Your choice is Rock!");
                Console.WriteLine("Computer choice is Rock!");
                Console.WriteLine("It’s a tie. Play again!");
                Console.WriteLine("Your score: " + userScore);
                Console.WriteLine("Computer score: " + computerScore);
            }
        }

        else if (computerChoice == "paper")
        {
            if (userChoice == "rock")
            {
                Console.WriteLine("Your choice is Rock!");
                Console.WriteLine("Computer choice is Paper!");
                Console.WriteLine("You Lose!");
                computerScore++;
                Console.WriteLine("Your score: " + userScore);
                Console.WriteLine("Computer score: " + computerScore);
            }
            else if (userChoice == "scissors")
            {
                Console.WriteLine("Your choice is Scissors!");
                Console.WriteLine("Computer choice is Paper!");
                Console.WriteLine("You Win!");
                userScore++;
                Console.WriteLine("Your score: " + userScore);
                Console.WriteLine("Computer score: " + computerScore);
            }
            else
            {
                Console.WriteLine("Your choice is Paper!");
                Console.WriteLine("Computer choice is Paper!");
                Console.WriteLine("It’s a tie. Play again!");
                Console.WriteLine("Your score: " + userScore);
                Console.WriteLine("Computer score: " + computerScore);
            }
        }

        else
        {
            if (userChoice == "rock")
            {
                Console.WriteLine("Your choice is Rock!");
                Console.WriteLine("Computer choice is Scissors!");
                Console.WriteLine("You Win!");
                userScore++;
                Console.WriteLine("Your score: " + userScore);
                Console.WriteLine("Computer score: " + computerScore);
            }
            else if (userChoice == "paper")
            {
                Console.WriteLine("Your choice is Paper!");
                Console.WriteLine("Computer choice is Scissors!");
                Console.WriteLine("You Lose!");
                computerScore++;
                Console.WriteLine("Your score: " + userScore);
                Console.WriteLine("Computer score: " + computerScore);
            }
            else
            {
                Console.WriteLine("Your choice is Scissors!");
                Console.WriteLine("Computer choice is Scissors!");
                Console.WriteLine("It’s a tie. Play again!");
                Console.WriteLine("Your score: " + userScore);
                Console.WriteLine("Computer score: " + computerScore);
            }
        }
    } while (userScore < 3 && computerScore < 3);

    if (userScore == 3)
    {
        Console.WriteLine("You Win the Game!");
        Console.WriteLine("Congratulations!");
    }
    else
    {
        Console.WriteLine("You Lose the Game!");
    }
    
    Console.WriteLine("Do you want to play again? Press 'y' or 'Y' to continue, any other key to exit.");
    string? input = Console.ReadLine();

    if (!string.IsNullOrEmpty(input))
    {
        answer = char.ToUpper(input[0]);
    }
    else
        answer = 'N';
} while (answer == 'Y');

Console.WriteLine("Thank you for playing Rock Paper Scissors Game!");
Console.WriteLine("Goodbye!");

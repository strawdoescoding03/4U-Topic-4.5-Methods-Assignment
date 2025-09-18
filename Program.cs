namespace _4U_Topic_4._5_Methods_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KnockKnockJoke();
        }
        


        static void KnockKnockJoke()
        {
            string userInput;

            Console.WriteLine("Knock, knock.");
            userInput = Console.ReadLine();
            while (userInput.ToLower() != "who's there?" && userInput.ToLower() != "whos there?")
            {
                Console.WriteLine("I said knock knock!");
                userInput = Console.ReadLine();
            }
            Thread.Sleep(1000);
            Console.WriteLine("Cash");
            userInput = Console.ReadLine();
            while (userInput.ToLower() != "cash who?")
            {
                Console.WriteLine("You're no fun. Try again.");
                userInput = Console.ReadLine();
            }
            Thread.Sleep(2000);
            Console.WriteLine("I prefer peanuts.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue.");
            Console.ReadLine();
            Console.Clear();
        }

        static void AsciiArt()
        {
            Console.WriteLine("               _ _       ll ll");
            Console.WriteLine("      .-'''''-. / 7_> /7    |/");
            Console.WriteLine("     /         ll.'`  `',.--//");
            Console.WriteLine("   -(    Y2K    I      I  @@ L");
            Console.WriteLine("     '-.....-' __ / | l   (`))");
            Console.WriteLine("                /   /  /");
            Console.WriteLine("                 l  l");





        }
    }
}

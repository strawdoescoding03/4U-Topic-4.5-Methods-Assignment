namespace _4U_Topic_4._5_Methods_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool alienArt, batmanArt, bugArt ;

            alienArt = false;
            batmanArt = false;
            bugArt = false;

            KnockKnockJoke();

            while(!alienArt || !batmanArt || !bugArt)
            {
                Console.WriteLine("Which ASCII art would you like to see?");
                Console.WriteLine("1. Bug");
                Console.WriteLine("2. Batman");
                Console.WriteLine("3. Alien");
                Console.Write("Enter the number of your choice: ");
                string choice = Console.ReadLine();
                Console.Clear();
                switch (choice) // switch statement to call the appropriate method based on user input
                {
                    case "1": // if user enters 1, call AsciiArtBug method
                        if (!bugArt)
                        {
                            AsciiArtBug();
                            bugArt = true;
                        }
                        else
                        {
                            Console.WriteLine("You have already viewed the bug ASCII art.");
                        }
                        break;
                    case "2": // if user enters 2, call AsciiArtBatman method
                        if (!batmanArt)
                        {
                            AsciiArtBatman();
                            batmanArt = true;
                        }
                        else
                        {
                            Console.WriteLine("You have already viewed the Batman ASCII art.");
                        }
                        break;
                    case "3": //if user enters 3, call AlienAsciiArt method
                        if (!alienArt)
                        {
                            AlienAsciiArt();
                            alienArt = true;
                        }
                        else
                        {
                            Console.WriteLine("You have already viewed the alien ASCII art.");
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
                        break;
                }
                if (alienArt == true && batmanArt == true && bugArt == true)
                {
                    Console.WriteLine();
                    Console.WriteLine("Press any key to continue.");
                    Console.ReadLine();
                    Console.Clear();
                }


            }

          
        }
        

        static void KnockKnockJoke()
        {
            string userInput;

            Console.WriteLine("Knock, knock.");
            userInput = Console.ReadLine();
            while (userInput.ToLower().Trim() != "who's there" && userInput.ToLower() != "whos there")
            {
                Console.WriteLine("I said knock knock!");
                userInput = Console.ReadLine();
            }
            Thread.Sleep(1000);
            Console.WriteLine("Cash");
            userInput = Console.ReadLine();
            while (userInput.ToLower().Trim() != "cash who")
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

        static void AsciiArtBug()
        {
            Console.WriteLine("Here is some ASCII art of a bug:");
            Console.WriteLine("               _ _       ll ll");
            Console.WriteLine("      .-'''''-. / 7_> /7    |/");
            Console.WriteLine("     /         ll.'`  `',.--//");
            Console.WriteLine("   -(           I      I  @@ L");
            Console.WriteLine("     '-.....-' __ / | l   (`))");
            Console.WriteLine("                /   /  /");
            Console.WriteLine("                 l  l");

        }

        static void AsciiArtBatman()
        {
            Console.WriteLine("F O R  G O T H A M ");
            Console.WriteLine();
            Console.WriteLine("       _,    _   _    ,_");
            Console.WriteLine("  .o888P     Y8o8Y     Y888o.");
            Console.WriteLine(" d88888      88888      88888b");
            Console.WriteLine("d888888b_  _d88888b_  _d888888b");
            Console.WriteLine("8888888888888888888888888888888");
            Console.WriteLine("8888888888888888888888888888888");
            Console.WriteLine("YJGS8^Y888P^Y888P^Y888P^Y8888P");
            Console.WriteLine(" Y888   '8'   Y8P   '8'   888Y");
            Console.WriteLine("  '8o          V          o8'");
            Console.WriteLine("    `                     `");
        }

        static void AlienAsciiArt()
        {
            Console.WriteLine("     _                      _______                      _");
            Console.WriteLine("  _dMMMb._              .adOOOOOOOOOba.              _,dMMMb_");
            Console.WriteLine(" dP'  ~YMMb            dOOOOOOOOOOOOOOOb            dMMP~  `Yb");
            Console.WriteLine(" V      ~'Mb          dOOOOOOOOOOOOOOOOOb          dM'~      V");
            Console.WriteLine("          `Mb.       dOOOOOOOOOOOOOOOOOOOb       ,dM");
            Console.WriteLine("           `YMb._   |OOOOOOOOOOOOOOOOOOOOO|   _,dMP'");
            Console.WriteLine("      __     `YMMM| OP'~`YOOOOOOOOOOOP'~`YO |MMMY'     __");
            Console.WriteLine("     dMMMb.     `YMMb `   'OOOOOOOO'   ' dMMY'     .dMMMb");
            Console.WriteLine(" _,dP~  `YMba_      OOb      `OOO'      dOO      _aMMP'  ~Yb._");
            Console.WriteLine("            `YMMMM\\`OOOo     OOO     oOOO'/MMMMP'");
            Console.WriteLine("     ,aa.     `~YMMb `OOOb._,dOOOb._,dOOO'dMMP~'       ,aa.");
            Console.WriteLine("   ,dMYYMba._         `OOOOOOOOOOOOOOOOO'         _,adMYYMb.");
            Console.WriteLine("  ,MP'   `YMMba._      OOOOOOOOOOOOOOOOO       _,adMMP'   `YM.");
            Console.WriteLine("  MP'        ~YMMMba._ YOOOOPVVVVVYOOOOP  _,adMMMMP~       `YM");
            Console.WriteLine("  YMb           ~YMMMM\\`OOOOI`````IOOOOO'/MMMMP~           dMP");
            Console.WriteLine("   `Mb.           `YMMMb`OOOI,,,,,IOOOO'dMMMP'           ,dM'");
            Console.WriteLine("     `'                  `OObNNNNNdOO'                   `'");
            Console.WriteLine("                          `~OOOOO~'");

        }
    }
}
